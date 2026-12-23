// What the app asks of the iPhone itself: a tap that can be felt, and what its owner has set for motion and text size.
#import <UIKit/UIKit.h>
#import "UnityInterface.h"

extern "C" {

// 0 a light tap, 1 a firmer one, 2 hard plastic clicking home, 3 a choice changing, 4 well done
void CubewiseFeel(int kind)
{
    if (kind == 3) { [[[UISelectionFeedbackGenerator alloc] init] selectionChanged]; return; }
    if (kind == 4) { [[[UINotificationFeedbackGenerator alloc] init] notificationOccurred:UINotificationFeedbackTypeSuccess]; return; }
    UIImpactFeedbackStyle style = kind == 0 ? UIImpactFeedbackStyleLight : kind == 1 ? UIImpactFeedbackStyleMedium : UIImpactFeedbackStyleRigid;
    [[[UIImpactFeedbackGenerator alloc] initWithStyle:style] impactOccurredWithIntensity:(kind == 2 ? 0.7 : 1.0)];
}

bool CubewiseCalm()
{
    return UIAccessibilityIsReduceMotionEnabled();
}

bool CubewiseSolid()
{
    return UIAccessibilityIsReduceTransparencyEnabled() || UIAccessibilityDarkerSystemColorsEnabled();
}

bool CubewiseNight()
{
    return UIScreen.mainScreen.traitCollection.userInterfaceStyle == UIUserInterfaceStyleDark;
}

// how much bigger than usual the phone's owner likes text: 1 is the usual
float CubewiseTextSize()
{
    return [[UIFontMetrics defaultMetrics] scaledValueForValue:100.0] / 100.0;
}

// How far down from the window's top its own buttons (close, make small, make large) reach, in the screen's dots: a
// tablet shows them inside the app's window when that isn't the whole screen, over whatever the app has there. The safe
// area doesn't count them. 0 where there are none: then both upper corners take the same room.
float CubewiseWindowButtons()
{
    if (@available(iOS 26.0, *))
    {
        UIView* view = UnityGetGLView();
        if (view == nil) return 0;
        UIEdgeInsets beside = [view edgeInsetsForLayoutRegion:[UIViewLayoutRegion safeAreaLayoutRegionWithCornerAdaptation:UIViewLayoutRegionAdaptivityAxisHorizontal]];
        UIEdgeInsets below = [view edgeInsetsForLayoutRegion:[UIViewLayoutRegion safeAreaLayoutRegionWithCornerAdaptation:UIViewLayoutRegionAdaptivityAxisVertical]];
        return fabs(beside.left - beside.right) < 1 ? 0 : below.top * view.contentScaleFactor;
    }
    return 0;
}

}
