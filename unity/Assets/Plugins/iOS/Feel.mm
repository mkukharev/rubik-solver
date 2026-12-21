// What the app asks of the iPhone itself: a tap that can be felt, and what its owner has set for motion and text size.
#import <UIKit/UIKit.h>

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

}
