// Buys a course's lessons in Apple's shop, and finds what was bought before (StoreKit 2). Apple signs each purchase and
// the phone checks the signature: nothing goes anywhere of ours. The app asks how things stand as it draws (Shop.cs).
import Foundation
import StoreKit

final class CubewiseShop {
    static let shared = CubewiseShop()
    let lock = NSLock()
    var products: [String: Product] = [:]
    var owned = Set<String>()
    // what the last purchase or restore came to: 0 nothing asked, 1 waiting, 2 done, 3 not bought (the grown-up said
    // no), 4 failed, 5 waiting for a grown-up of the family to approve it (Ask to Buy)
    var state: Int32 = 0
    // goes up whenever what's owned may have changed, also with nothing asked: an approval, a refund, another device
    var changed: Int32 = 0
    var listening: [Task<Void, Never>] = []
    var wanted: [String] = []
    // The shop is asked one thing at a time, and a purchase waits for what was asked before it: with prices asked for in
    // the middle of one, purchases twice hung for good in Apple's test shop. Why was never found.
    var asking: Task<Void, Never>?

    func locked<T>(_ work: () -> T) -> T { lock.lock(); defer { lock.unlock() }; return work() }

    func ask(_ ids: [String]) {
        locked { wanted = ids }
        if listening.isEmpty {
            listening = [
                Task.detached { for await result in Transaction.updates { await self.take(result) } },
                // another account's country has other prices
                Task.detached { for await _ in Storefront.updates { self.ask() } }
            ]
        }
        ask()
    }

    // while something is being bought, nothing: the page asks again when that's over
    func ask() {
        locked {
            if state == 1 { return }
            let before = asking
            asking = Task { await before?.value; await mine(); await prices() }
        }
    }

    func prices() async {
        guard let found = try? await Product.products(for: locked { wanted }) else { return }
        locked { for product in found { products[product.id] = product } }
    }

    // every course this account has bought, and not had refunded; looked at again if something was bought meanwhile
    func mine() async {
        var settled = false
        while !settled {
            let before = locked { changed }
            var found = Set<String>()
            for await result in Transaction.currentEntitlements {
                if case .verified(let transaction) = result, transaction.revocationDate == nil { found.insert(transaction.productID) }
            }
            settled = locked {
                if changed != before { return false }
                owned = found
                changed += 1
                return true
            }
        }
    }

    func take(_ result: VerificationResult<Transaction>) async {
        guard case .verified(let transaction) = result else { return }
        locked {
            if transaction.revocationDate == nil { owned.insert(transaction.productID) } else { owned.remove(transaction.productID) }
            changed += 1
        }
        await transaction.finish()
    }

    func buy(_ id: String) {
        let before = locked { state = 1; return asking }
        Task {
            await before?.value
            var product = locked { products[id] }
            if product == nil { product = try? await Product.products(for: [id]).first }
            guard let product else { locked { state = 4 }; return }
            locked { products[id] = product }
            do {
                switch try await product.purchase() {
                case .success(let result):
                    guard case .verified = result else { locked { state = 4 }; return }
                    await take(result)
                    locked { state = 2 }
                case .pending: locked { state = 5 }
                case .userCancelled: locked { state = 3 }
                @unknown default: locked { state = 4 }
                }
            } catch { locked { state = 4 } }
        }
    }

    // asks Apple for this account's purchases again; it may ask the grown-up to sign in
    func restore() {
        let before = locked { state = 1; return asking }
        Task {
            await before?.value
            do {
                try await AppStore.sync()
                await mine()
                locked { state = 2 }
            } catch StoreKitError.userCancelled {
                locked { state = 3 }
            } catch {
                await mine()
                locked { state = 4 }
            }
        }
    }
}

@_cdecl("CubewiseShopAsk")
public func CubewiseShopAsk(_ ids: UnsafePointer<CChar>) {
    CubewiseShop.shared.ask(String(cString: ids).split(separator: ",").map(String.init))
}

// in the grown-up's own money and way of writing it, or nothing if the shop hasn't said; freed by the caller
@_cdecl("CubewiseShopPrice")
public func CubewiseShopPrice(_ id: UnsafePointer<CChar>) -> UnsafeMutablePointer<CChar>? {
    let shop = CubewiseShop.shared, key = String(cString: id)
    return strdup(shop.locked { shop.products[key]?.displayPrice } ?? "")
}

@_cdecl("CubewiseShopOwned")
public func CubewiseShopOwned(_ id: UnsafePointer<CChar>) -> Bool {
    let shop = CubewiseShop.shared, key = String(cString: id)
    return shop.locked { shop.owned.contains(key) }
}

@_cdecl("CubewiseShopBuy")
public func CubewiseShopBuy(_ id: UnsafePointer<CChar>) { CubewiseShop.shared.buy(String(cString: id)) }

@_cdecl("CubewiseShopRestore")
public func CubewiseShopRestore() { CubewiseShop.shared.restore() }

@_cdecl("CubewiseShopState")
public func CubewiseShopState() -> Int32 { let shop = CubewiseShop.shared; return shop.locked { shop.state } }

@_cdecl("CubewiseShopChanged")
public func CubewiseShopChanged() -> Int32 { let shop = CubewiseShop.shared; return shop.locked { shop.changed } }
