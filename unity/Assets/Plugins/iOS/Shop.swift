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
    // what went wrong last, in Apple's words, for the log and for whoever tries the app before it's in the shop
    var trouble = ""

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
            asking = Task { await Self.settle(before, 8); await mine(); await prices() }
        }
    }

    // Waits for something, but not for ever: looking for what was bought is known to hang now and then, and buying must
    // not wait for that.
    static func settle(_ task: Task<Void, Never>?, _ seconds: Double) async {
        guard let task else { return }
        await withCheckedContinuation { (done: CheckedContinuation<Void, Never>) in
            let once = Once { done.resume() }
            Task { await task.value; once.fire() }
            Task { try? await Task.sleep(nanoseconds: UInt64(seconds * 1_000_000_000)); once.fire() }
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
            // asked for one by one too: after the app is put on again, the list above has been seen empty
            for id in locked({ wanted }) where !found.contains(id) {
                if case .verified(let transaction)? = await Transaction.latest(for: id), transaction.revocationDate == nil { found.insert(id) }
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
            await Self.settle(before, 8)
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
            } catch { failed("buy", error); locked { state = 4 } }
        }
    }

    func failed(_ what: String, _ error: Error) {
        locked { trouble = String("\(what): \(error)".prefix(160)) }
        NSLog("[Cubewise] shop, %@: %@", what, String(describing: error))
    }

    // "I bought it before". What the phone knows already comes first, which needs no signing in. Then Apple is asked,
    // which may have the grown-up sign in; that call fails now and then in TestFlight, so after it the older way of
    // asking is tried too. If that finds nothing either, it isn't said that nothing was bought: who knows.
    func restore(_ id: String) {
        let before = locked { state = 1; trouble = ""; return asking }
        Task {
            await Self.settle(before, 8)
            await Self.settle(Task { await mine() }, 8)
            if locked({ owned.contains(id) }) { locked { state = 2 }; return }
            var wrong = false
            do { try await AppStore.sync() }
            catch StoreKitError.userCancelled { locked { state = 3 }; return }
            catch {
                failed("sync", error)
                wrong = true
                do { try await OlderRestore().ask() }
                catch SKError.paymentCancelled { locked { state = 3 }; return }
                catch { failed("restore", error) }
            }
            await Self.settle(Task { await mine() }, 8)
            locked { state = owned.contains(id) || !wrong ? 2 : 4 }
        }
    }
}

// does something the first time it's told to, and never again
final class Once {
    private let lock = NSLock()
    private var work: (() -> Void)?
    init(_ work: @escaping () -> Void) { self.work = work }
    func fire() { lock.lock(); let now = work; work = nil; lock.unlock(); now?() }
}

// Apple's way of asking from before StoreKit 2, by another road to the same purchases.
final class OlderRestore: NSObject, SKPaymentTransactionObserver {
    private var done: CheckedContinuation<Void, Error>?

    @MainActor func ask() async throws {
        SKPaymentQueue.default().add(self)
        defer { SKPaymentQueue.default().remove(self) }
        try await withCheckedThrowingContinuation { done = $0; SKPaymentQueue.default().restoreCompletedTransactions() }
    }

    func paymentQueue(_ queue: SKPaymentQueue, updatedTransactions transactions: [SKPaymentTransaction]) {
        for transaction in transactions where transaction.transactionState == .restored { queue.finishTransaction(transaction) }
    }
    func paymentQueueRestoreCompletedTransactionsFinished(_ queue: SKPaymentQueue) { done?.resume(); done = nil }
    func paymentQueue(_ queue: SKPaymentQueue, restoreCompletedTransactionsFailedWithError error: Error) { done?.resume(throwing: error); done = nil }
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
public func CubewiseShopRestore(_ id: UnsafePointer<CChar>) { CubewiseShop.shared.restore(String(cString: id)) }

// what went wrong last, but only where the app is being tried (TestFlight, Xcode): a family is never shown it
@_cdecl("CubewiseShopTrouble")
public func CubewiseShopTrouble() -> UnsafeMutablePointer<CChar>? {
    let shop = CubewiseShop.shared, tried = Bundle.main.appStoreReceiptURL?.lastPathComponent == "sandboxReceipt"
    return strdup(tried ? shop.locked { shop.trouble } : "")
}

@_cdecl("CubewiseShopState")
public func CubewiseShopState() -> Int32 { let shop = CubewiseShop.shared; return shop.locked { shop.state } }

@_cdecl("CubewiseShopChanged")
public func CubewiseShopChanged() -> Int32 { let shop = CubewiseShop.shared; return shop.locked { shop.changed } }
