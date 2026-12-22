package cubewise;

import android.app.Activity;
import com.android.billingclient.api.AcknowledgePurchaseParams;
import com.android.billingclient.api.BillingClient;
import com.android.billingclient.api.BillingClientStateListener;
import com.android.billingclient.api.BillingFlowParams;
import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.PendingPurchasesParams;
import com.android.billingclient.api.ProductDetails;
import com.android.billingclient.api.Purchase;
import com.android.billingclient.api.QueryProductDetailsParams;
import com.android.billingclient.api.QueryPurchasesParams;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.ConcurrentHashMap;

/* Buys a course's lessons in Google Play, and finds what was bought before (Play Billing). Play checks each purchase
   itself: nothing goes anywhere of ours. The app asks how things stand as it draws (Shop.cs), as on the iPhone
   (Shop.swift), with the same numbers. */
public final class Shop {
    static BillingClient client;
    static final Map<String, ProductDetails> products = new ConcurrentHashMap<>();
    static final Set<String> owned = ConcurrentHashMap.newKeySet();
    /* what the last purchase or restore came to: 0 nothing asked, 1 waiting, 2 done, 3 not bought, 4 failed, 5 paid
       some other way that hasn't come through yet */
    static volatile int state;
    /* goes up whenever what's owned may have changed, also with nothing asked */
    static volatile int changed;
    static String[] wanted = new String[0];

    public static void ask(Activity activity, String ids) {
        wanted = ids.split(",");
        if (client == null) {
            client = BillingClient.newBuilder(activity.getApplicationContext())
                .setListener(Shop::updated)
                .enablePendingPurchases(PendingPurchasesParams.newBuilder().enableOneTimeProducts().build())
                .enableAutoServiceReconnection()
                .build();
        }
        if (client.isReady()) { find(); mine(null); return; }
        client.startConnection(new BillingClientStateListener() {
            @Override public void onBillingSetupFinished(BillingResult result) {
                if (result.getResponseCode() == BillingClient.BillingResponseCode.OK) { find(); mine(null); }
            }
            @Override public void onBillingServiceDisconnected() { }
        });
    }

    static void find() {
        List<QueryProductDetailsParams.Product> list = new ArrayList<>();
        for (String id : wanted)
            list.add(QueryProductDetailsParams.Product.newBuilder().setProductId(id).setProductType(BillingClient.ProductType.INAPP).build());
        client.queryProductDetailsAsync(QueryProductDetailsParams.newBuilder().setProductList(list).build(), (result, found) -> {
            if (result.getResponseCode() != BillingClient.BillingResponseCode.OK) return;
            for (ProductDetails details : found.getProductDetailsList()) products.put(details.getProductId(), details);
            changed++;
        });
    }

    /* every course this account has bought; then, if asked, says the restore is done */
    static void mine(Runnable then) {
        client.queryPurchasesAsync(QueryPurchasesParams.newBuilder().setProductType(BillingClient.ProductType.INAPP).build(), (result, purchases) -> {
            if (result.getResponseCode() != BillingClient.BillingResponseCode.OK) { if (then != null) state = 4; return; }
            for (Purchase purchase : purchases) take(purchase);
            changed++;
            if (then != null) then.run();
        });
    }

    /* a purchase Play hasn't been told was received is given back after three days */
    static void take(Purchase purchase) {
        if (purchase.getPurchaseState() != Purchase.PurchaseState.PURCHASED) return;
        owned.addAll(purchase.getProducts());
        if (!purchase.isAcknowledged())
            client.acknowledgePurchase(AcknowledgePurchaseParams.newBuilder().setPurchaseToken(purchase.getPurchaseToken()).build(), result -> { });
    }

    static void updated(BillingResult result, List<Purchase> purchases) {
        int code = result.getResponseCode();
        if (code == BillingClient.BillingResponseCode.OK && purchases != null) {
            boolean pending = false;
            for (Purchase purchase : purchases) {
                take(purchase);
                pending |= purchase.getPurchaseState() == Purchase.PurchaseState.PENDING;
            }
            changed++;
            state = pending ? 5 : 2;
        }
        else if (code == BillingClient.BillingResponseCode.USER_CANCELED) state = 3;
        else if (code == BillingClient.BillingResponseCode.ITEM_ALREADY_OWNED) mine(() -> state = 2);
        else state = 4;
    }

    /* in the grown-up's own money and way of writing it, or nothing if Play hasn't said */
    public static String price(String id) {
        ProductDetails details = products.get(id);
        if (details == null || details.getOneTimePurchaseOfferDetailsList() == null || details.getOneTimePurchaseOfferDetailsList().isEmpty()) return "";
        return details.getOneTimePurchaseOfferDetailsList().get(0).getFormattedPrice();
    }

    public static boolean owned(String id) { return owned.contains(id); }
    public static int state() { return state; }
    public static int changed() { return changed; }

    public static void buy(Activity activity, String id) {
        state = 1;
        ProductDetails details = products.get(id);
        if (client == null || !client.isReady() || details == null) { state = 4; return; }
        BillingFlowParams params = BillingFlowParams.newBuilder()
            .setProductDetailsParamsList(Collections.singletonList(BillingFlowParams.ProductDetailsParams.newBuilder().setProductDetails(details).build()))
            .build();
        activity.runOnUiThread(() -> {
            if (client.launchBillingFlow(activity, params).getResponseCode() != BillingClient.BillingResponseCode.OK) state = 4;
        });
    }

    public static void restore() {
        state = 1;
        if (client == null || !client.isReady()) { state = 4; return; }
        mine(() -> state = 2);
    }
}
