// Reads a line out loud in the iPhone's own voice: made on the phone, with no network and nothing recorded.
#import <AVFoundation/AVFoundation.h>

static AVSpeechSynthesizer* speaker;

// the best voice the phone has for the language the lines are in ("en-GB"): its owner's kind of that language if the
// phone speaks it (an American's English), else the kind asked for
static AVSpeechSynthesisVoice* Voice(NSString* asked)
{
    NSString* wanted = [AVSpeechSynthesisVoice currentLanguageCode];
    if (asked.length < 2 || ![wanted hasPrefix:[asked substringToIndex:2]]) wanted = asked;
    AVSpeechSynthesisVoice* best = nil;
    for (AVSpeechSynthesisVoice* voice in [AVSpeechSynthesisVoice speechVoices])
        if ([voice.language isEqualToString:wanted] && (!best || voice.quality > best.quality)) best = voice;
    return best ?: [AVSpeechSynthesisVoice voiceWithLanguage:wanted];
}

extern "C" {

// says this instead of whatever it was saying; nothing, to be quiet
void CubewiseSpeak(const char* text, const char* language)
{
    if (!speaker) speaker = [[AVSpeechSynthesizer alloc] init];
    [speaker stopSpeakingAtBoundary:AVSpeechBoundaryImmediate];
    if (!text || !*text) return;
    AVSpeechUtterance* line = [AVSpeechUtterance speechUtteranceWithString:[NSString stringWithUTF8String:text]];
    line.voice = Voice(language ? [NSString stringWithUTF8String:language] : @"en-GB");
    // a little slower than talk between grown-ups
    line.rate = AVSpeechUtteranceDefaultSpeechRate * 0.9;
    [speaker speakUtterance:line];
}

}
