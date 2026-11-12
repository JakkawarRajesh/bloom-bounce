#import <UIKit/UIKit.h>
#import "UnityAppController.h"

extern "C" void BloomShareText(const char* text)
{
    NSString* message = text ? [NSString stringWithUTF8String:text] : @"";
    dispatch_async(dispatch_get_main_queue(), ^{
        UIViewController* presenter = UnityGetGLViewController();
        while (presenter.presentedViewController) presenter = presenter.presentedViewController;
        if (!presenter || !presenter.view.window) return;
        UIActivityViewController* share = [[UIActivityViewController alloc] initWithActivityItems:@[message] applicationActivities:nil];
        UIPopoverPresentationController* popover = share.popoverPresentationController;
        if (popover) {
            popover.sourceView = presenter.view;
            popover.sourceRect = CGRectMake(CGRectGetMidX(presenter.view.bounds), CGRectGetMidY(presenter.view.bounds), 1, 1);
            popover.permittedArrowDirections = 0;
        }
        [presenter presentViewController:share animated:YES completion:nil];
    });
}
