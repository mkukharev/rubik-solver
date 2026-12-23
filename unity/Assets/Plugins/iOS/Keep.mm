// Adds a picture to the iPhone's photos. The app asks only to add, never to look, and the phone asks its owner first.
#import <Photos/Photos.h>

// 0 not known yet, 1 kept, 2 not kept (not allowed, or it failed)
static int kept;

extern "C" {

void CubewiseKeepPicture(const unsigned char* png, int length)
{
    kept = 0;
    NSData* data = [NSData dataWithBytes:png length:length];
    [PHPhotoLibrary requestAuthorizationForAccessLevel:PHAccessLevelAddOnly handler:^(PHAuthorizationStatus status) {
        if (status != PHAuthorizationStatusAuthorized && status != PHAuthorizationStatusLimited) { kept = 2; return; }
        [[PHPhotoLibrary sharedPhotoLibrary] performChanges:^{
            [[PHAssetCreationRequest creationRequestForAsset] addResourceWithType:PHAssetResourceTypePhoto data:data options:nil];
        } completionHandler:^(BOOL success, NSError* error) { kept = success ? 1 : 2; }];
    }];
}

int CubewiseKept()
{
    return kept;
}

// 1 if the phone hasn't asked its owner yet, and would now
int CubewiseKeepAsks()
{
    return [PHPhotoLibrary authorizationStatusForAccessLevel:PHAccessLevelAddOnly] == PHAuthorizationStatusNotDetermined ? 1 : 0;
}

}
