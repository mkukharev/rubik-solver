package cubewise;

import android.app.Activity;
import android.content.pm.ActivityInfo;
import android.graphics.drawable.GradientDrawable;
import android.view.View;
import android.view.Window;
import android.view.WindowManager;
import androidx.core.view.WindowCompat;
import androidx.core.view.WindowInsetsControllerCompat;

/* The phone's clock and its bar for going back and home stay in sight, as on an iPhone. With them hidden, as the engine
   would have it, "back" took two swipes, the first only to bring the bars out, and a new phone began with a card of its
   own about full screens. The engine keeps the page between the two bars; behind them is what's behind the page, its
   colour at the top and at the bottom, and they're written dark by day and light by night. */
public final class Bars {
    public static void dress(Activity activity, boolean night, int top, int bottom) {
        activity.runOnUiThread(() -> {
            Window window = activity.getWindow();
            /* the engine sets this at every start, whatever it's told */
            window.clearFlags(WindowManager.LayoutParams.FLAG_FULLSCREEN);
            View page = window.getDecorView();
            page.setBackground(new GradientDrawable(GradientDrawable.Orientation.TOP_BOTTOM, new int[] { top, bottom }));
            /* before Android 15 the bars have colours of their own */
            window.setStatusBarColor(top);
            window.setNavigationBarColor(bottom);
            WindowInsetsControllerCompat bars = WindowCompat.getInsetsController(window, page);
            bars.setAppearanceLightStatusBars(!night);
            bars.setAppearanceLightNavigationBars(!night);
        });
    }

    /* Which way up the page may be: the activity asks this whatever way the engine wants (Setup.Manners). A phone is held
       upright. A tablet turns every way its owner lets it, and so does a phone while it's unfolded: Android's own line
       between the two. */
    public static int way(Activity activity) {
        return activity.getResources().getConfiguration().smallestScreenWidthDp >= 600
            ? ActivityInfo.SCREEN_ORIENTATION_FULL_USER : ActivityInfo.SCREEN_ORIENTATION_PORTRAIT;
    }
}
