// Ucte Uc: reklam olcumu (Firebase Analytics + Facebook Core), oyun ici olaylar ve cokme kaydi (Crashlytics).
// Pod'lar Editor/UUOlcumDependencies.xml ile gelir; yoksa bu dosya bos derlenir.
#import <UIKit/UIKit.h>

#if __has_include(<FirebaseCore/FirebaseCore.h>)
#import <FirebaseCore/FirebaseCore.h>
#define UU_FIREBASE 1
#endif

#if __has_include(<FirebaseAnalytics/FirebaseAnalytics.h>)
#import <FirebaseAnalytics/FirebaseAnalytics.h>
#define UU_ANALITIK 1
#endif

#if __has_include(<FirebaseCrashlytics/FirebaseCrashlytics.h>)
#import <FirebaseCrashlytics/FirebaseCrashlytics.h>
#define UU_COKME 1
#endif

#if __has_include(<FBSDKCoreKit/FBSDKCoreKit.h>)
// FBSDKCoreKit-Swift.h bu iki cercevenin protokollerini kullanir; once onlar gelmeli
#import <AuthenticationServices/AuthenticationServices.h>
#import <SafariServices/SafariServices.h>
#import <FBSDKCoreKit/FBSDKCoreKit.h>
#if __has_include(<FBSDKCoreKit/FBSDKCoreKit-Swift.h>)
#import <FBSDKCoreKit/FBSDKCoreKit-Swift.h>
#endif
#define UU_FACEBOOK 1
#endif

@interface UUOlcum : NSObject
@end

@implementation UUOlcum
+ (void)load
{
    [[NSNotificationCenter defaultCenter] addObserverForName:UIApplicationDidFinishLaunchingNotification object:nil queue:[NSOperationQueue mainQueue] usingBlock:^(NSNotification *note) {
#ifdef UU_FIREBASE
        if ([FIRApp defaultApp] == nil && [[NSBundle mainBundle] pathForResource:@"GoogleService-Info" ofType:@"plist"] != nil)
            [FIRApp configure];
#endif
#ifdef UU_FACEBOOK
        if ([[NSBundle mainBundle] objectForInfoDictionaryKey:@"FacebookAppID"] != nil)
            [[FBSDKApplicationDelegate sharedInstance] application:[UIApplication sharedApplication] didFinishLaunchingWithOptions:note.userInfo];
#endif
    }];
}
@end

static NSString* UUMetin(const char* s) { return s ? ([NSString stringWithUTF8String:s] ?: @"") : @""; }

extern "C"
{
    void UU_Olay(const char* ad, const char* json)
    {
#if defined(UU_FIREBASE) && defined(UU_ANALITIK)
        NSString* a = UUMetin(ad);
        id o = [NSJSONSerialization JSONObjectWithData:[UUMetin(json) dataUsingEncoding:NSUTF8StringEncoding] options:0 error:nil];
        NSDictionary* p = [o isKindOfClass:[NSDictionary class]] ? (NSDictionary*)o : nil;
        if (a.length == 0) return;
        dispatch_async(dispatch_get_main_queue(), ^{ if ([FIRApp defaultApp] != nil) [FIRAnalytics logEventWithName:a parameters:p]; });
#endif
    }

    void UU_Hata(const char* ad, const char* mesaj, const char* iz)
    {
#if defined(UU_FIREBASE) && defined(UU_COKME)
        if ([FIRApp defaultApp] == nil) return;
        FIRExceptionModel* m = [FIRExceptionModel exceptionModelWithName:UUMetin(ad) reason:UUMetin(mesaj)];
        NSMutableArray<FIRStackFrame*>* f = [NSMutableArray array];
        for (NSString* s in [UUMetin(iz) componentsSeparatedByString:@"\n"])
            if (s.length > 0 && f.count < 60) [f addObject:[FIRStackFrame stackFrameWithSymbol:s file:@"" line:0]];
        m.stackTrace = f;
        [[FIRCrashlytics crashlytics] recordExceptionModel:m];
#endif
    }
}
