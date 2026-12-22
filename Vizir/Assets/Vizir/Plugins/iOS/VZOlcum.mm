// Vizir: reklam olcumu (Firebase Analytics + Facebook Core), oyun ici olaylar ve cokme kaydi (Crashlytics).
// Pod'lar Editor/VZOlcumDependencies.xml ile gelir; yoksa bu dosya bos derlenir.
#import <UIKit/UIKit.h>

#if __has_include(<FirebaseCore/FirebaseCore.h>)
#import <FirebaseCore/FirebaseCore.h>
#define VZ_FIREBASE 1
#endif

#if __has_include(<FirebaseAnalytics/FirebaseAnalytics.h>)
#import <FirebaseAnalytics/FirebaseAnalytics.h>
#define VZ_ANALITIK 1
#endif

#if __has_include(<FirebaseCrashlytics/FirebaseCrashlytics.h>)
#import <FirebaseCrashlytics/FirebaseCrashlytics.h>
#define VZ_COKME 1
#endif

#if __has_include(<FBSDKCoreKit/FBSDKCoreKit.h>)
// FBSDKCoreKit-Swift.h bu iki cercevenin protokollerini kullanir; once onlar gelmeli
#import <AuthenticationServices/AuthenticationServices.h>
#import <SafariServices/SafariServices.h>
#import <FBSDKCoreKit/FBSDKCoreKit.h>
#if __has_include(<FBSDKCoreKit/FBSDKCoreKit-Swift.h>)
#import <FBSDKCoreKit/FBSDKCoreKit-Swift.h>
#endif
#define VZ_FACEBOOK 1
#endif

@interface VZOlcum : NSObject
@end

@implementation VZOlcum
+ (void)load
{
    [[NSNotificationCenter defaultCenter] addObserverForName:UIApplicationDidFinishLaunchingNotification object:nil queue:[NSOperationQueue mainQueue] usingBlock:^(NSNotification *note) {
#ifdef VZ_FIREBASE
        if ([FIRApp defaultApp] == nil && [[NSBundle mainBundle] pathForResource:@"GoogleService-Info" ofType:@"plist"] != nil)
            [FIRApp configure];
#endif
#ifdef VZ_FACEBOOK
        if ([[NSBundle mainBundle] objectForInfoDictionaryKey:@"FacebookAppID"] != nil)
            [[FBSDKApplicationDelegate sharedInstance] application:[UIApplication sharedApplication] didFinishLaunchingWithOptions:note.userInfo];
#endif
    }];
}
@end

static NSString* VZMetin(const char* s) { return s ? ([NSString stringWithUTF8String:s] ?: @"") : @""; }

extern "C"
{
    void VZ_Olay(const char* ad, const char* json)
    {
#if defined(VZ_FIREBASE) && defined(VZ_ANALITIK)
        NSString* a = VZMetin(ad);
        id o = [NSJSONSerialization JSONObjectWithData:[VZMetin(json) dataUsingEncoding:NSUTF8StringEncoding] options:0 error:nil];
        NSDictionary* p = [o isKindOfClass:[NSDictionary class]] ? (NSDictionary*)o : nil;
        if (a.length == 0) return;
        dispatch_async(dispatch_get_main_queue(), ^{ if ([FIRApp defaultApp] != nil) [FIRAnalytics logEventWithName:a parameters:p]; });
#endif
    }

    void VZ_Hata(const char* ad, const char* mesaj, const char* iz)
    {
#if defined(VZ_FIREBASE) && defined(VZ_COKME)
        if ([FIRApp defaultApp] == nil) return;
        FIRExceptionModel* m = [FIRExceptionModel exceptionModelWithName:VZMetin(ad) reason:VZMetin(mesaj)];
        NSMutableArray<FIRStackFrame*>* f = [NSMutableArray array];
        for (NSString* s in [VZMetin(iz) componentsSeparatedByString:@"\n"])
            if (s.length > 0 && f.count < 60) [f addObject:[FIRStackFrame stackFrameWithSymbol:s file:@"" line:0]];
        m.stackTrace = f;
        [[FIRCrashlytics crashlytics] recordExceptionModel:m];
#endif
    }
}
