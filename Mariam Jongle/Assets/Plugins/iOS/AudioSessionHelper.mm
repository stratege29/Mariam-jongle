#import <AVFoundation/AVFoundation.h>

extern "C" {
    void MariamJongle_SetAudioPlayback() {
        NSError *error = nil;
        AVAudioSession *session = [AVAudioSession sharedInstance];

        // AVAudioSessionCategoryPlayback ignores the silent switch
        [session setCategory:AVAudioSessionCategoryPlayback
                        mode:AVAudioSessionModeDefault
                     options:0
                       error:&error];

        if (error) {
            NSLog(@"[MariamJongle] Failed to set audio session: %@", error.localizedDescription);
        } else {
            [session setActive:YES error:&error];
            NSLog(@"[MariamJongle] Audio session set to Playback (ignores silent switch)");
        }
    }
}
