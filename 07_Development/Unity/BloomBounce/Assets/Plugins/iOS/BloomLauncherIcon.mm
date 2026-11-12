#import <UIKit/UIKit.h>
#import "UnityAppController.h"

extern "C" void BloomSetIcon(const char* theme, const char* receiver)
{
    NSString* choice = theme ? [NSString stringWithUTF8String:theme] : @"";
    NSString* target = receiver ? [NSString stringWithUTF8String:receiver] : @"";
    dispatch_async(dispatch_get_main_queue(), ^{
        UIApplication* app = UIApplication.sharedApplication;
        if (![@[@"Morning", @"Afternoon", @"Night"] containsObject:choice] || !app.supportsAlternateIcons || app.applicationState != UIApplicationStateActive) {
            UnitySendMessage(target.UTF8String, "OnLauncherIconChanged", "unavailable"); return;
        }
        NSString* icon = [choice isEqualToString:@"Morning"] ? nil : [@"Bloom" stringByAppendingString:choice];
        if ([app.alternateIconName isEqualToString:icon] || (!app.alternateIconName && !icon)) {
            UnitySendMessage(target.UTF8String, "OnLauncherIconChanged", "success"); return;
        }
        [app setAlternateIconName:icon completionHandler:^(NSError* error) {
            dispatch_async(dispatch_get_main_queue(), ^{
                UnitySendMessage(target.UTF8String, "OnLauncherIconChanged", error ? "unavailable" : "success");
            });
        }];
    });
}
