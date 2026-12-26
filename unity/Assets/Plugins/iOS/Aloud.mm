// Heard in Silent Mode too (Maxim, 26 Dec 2026). Unity's sound, and the voice with it, is of the kind an iPhone mutes then (Ambient); this makes it
// the kind music and videos are (Playback), still mixed with whatever else is playing. Unity puts its own kind back
// whenever it starts the sound again, after a phone call or Siri, so this does it again then, and when the app comes back.
#import <AVFAudio/AVFAudio.h>
#import <UIKit/UIKit.h>

extern "C" void CubewiseAloud()
{
    AVAudioSession *session = AVAudioSession.sharedInstance;
    if (![session.category isEqualToString:AVAudioSessionCategoryPlayback])
        [session setCategory:AVAudioSessionCategoryPlayback withOptions:AVAudioSessionCategoryOptionMixWithOthers error:nil];

    static dispatch_once_t once;
    dispatch_once(&once, ^{
        for (NSNotificationName when in @[AVAudioSessionInterruptionNotification, AVAudioSessionMediaServicesWereResetNotification, UIApplicationDidBecomeActiveNotification])
            [NSNotificationCenter.defaultCenter addObserverForName:when object:nil queue:nil usingBlock:^(NSNotification *note) {
                // after Unity has done its own part
                dispatch_async(dispatch_get_main_queue(), ^{ CubewiseAloud(); });
            }];
    });
}
