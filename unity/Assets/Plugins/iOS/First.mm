// The first moment on an iPhone. The phone shows the app's start screen (the cube on the page's colour) only until the
// app's own window is up, and the engine then needs a second more before it can draw: black, in between. So the same
// start screen is laid over the app's view until the app says it has drawn its first frame (App.Loading), which has the
// same cube at the same place.
#import <UIKit/UIKit.h>
#import "UnityAppController.h"
#import "UI/UnityAppController+ViewHandling.h"
#import "UnityInterface.h"

static UIView* firstMoment;

@interface CubewiseAppController : UnityAppController
@end

@implementation CubewiseAppController
- (void)willStartWithViewController:(UIViewController*)controller
{
    [super willStartWithViewController:controller];
    NSDictionary* about = NSBundle.mainBundle.infoDictionary;
    bool pad = UIDevice.currentDevice.userInterfaceIdiom == UIUserInterfaceIdiomPad;
    NSString* name = about[pad ? @"UILaunchStoryboardName~ipad" : @"UILaunchStoryboardName~iphone"] ?: about[@"UILaunchStoryboardName"];
    if (name == nil || [NSBundle.mainBundle pathForResource:name ofType:@"storyboardc"] == nil) return;
    firstMoment = [[UIStoryboard storyboardWithName:name bundle:nil] instantiateInitialViewController].view;
    firstMoment.frame = self.rootView.bounds;
    firstMoment.autoresizingMask = UIViewAutoresizingFlexibleWidth | UIViewAutoresizingFlexibleHeight;
    firstMoment.userInteractionEnabled = NO;
    [self.rootView addSubview:firstMoment];
}
@end

IMPL_APP_CONTROLLER_SUBCLASS(CubewiseAppController)

extern "C" {

// the app has drawn: what's under the start screen now looks the same, so it can go
void CubewiseFirstDrawn()
{
    [firstMoment removeFromSuperview];
    firstMoment = nil;
    // a tablet's window (or a Mac's) no smaller than a small phone: under that a fingertip covers more than it means to
    UnityGetGLView().window.windowScene.sizeRestrictions.minimumSize = CGSizeMake(375, 700);
}

}
