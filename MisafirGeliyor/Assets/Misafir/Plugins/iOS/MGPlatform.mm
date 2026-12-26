#import <UIKit/UIKit.h>
#import <GameKit/GameKit.h>

// MisafirGeliyor v1.2: Hareketi Azalt, paylasim sayfasi ve Game Center (C# MGPlatform / MGGameCenter)
extern UIViewController* UnityGetGLViewController();

static NSString* MGStr(const char* s) { return s ? [NSString stringWithUTF8String:s] : @""; }

extern "C" bool co_reduce_motion()
{
    return UIAccessibilityIsReduceMotionEnabled();
}

extern "C" void co_share(const char* text, const char* path)
{
    NSString* t = MGStr(text);
    NSString* p = MGStr(path);
    dispatch_async(dispatch_get_main_queue(), ^{
        NSMutableArray* items = [NSMutableArray array];
        if (p.length > 0) {
            UIImage* img = [UIImage imageWithContentsOfFile:p];
            if (img) [items addObject:img];
        }
        [items addObject:t];
        UIActivityViewController* vc = [[UIActivityViewController alloc] initWithActivityItems:items applicationActivities:nil];
        UIViewController* root = UnityGetGLViewController();
        if (!root) return;
        UIPopoverPresentationController* pop = vc.popoverPresentationController;
        if (pop) {   // iPad: ekranin alt ortasindan acilir
            pop.sourceView = root.view;
            CGRect b = root.view.bounds;
            pop.sourceRect = CGRectMake(CGRectGetMidX(b), CGRectGetMaxY(b) * 0.82, 1, 1);
            pop.permittedArrowDirections = 0;
        }
        [root presentViewController:vc animated:YES completion:nil];
    });
}

// ---------------- Game Center ----------------

@interface MGGCDelegate : NSObject <GKGameCenterControllerDelegate>
@end
@implementation MGGCDelegate
- (void)gameCenterViewControllerDidFinish:(GKGameCenterViewController*)vc
{
    [vc dismissViewControllerAnimated:YES completion:nil];
}
@end

static MGGCDelegate* coGcDelegate = nil;
static BOOL coGcHandlerSet = NO;

extern "C" void co_gc_auth()
{
    dispatch_async(dispatch_get_main_queue(), ^{
        if (coGcHandlerSet) return;     // Apple isleyiciyi bir kez ister; tekrar acilista kendisi cagirir
        coGcHandlerSet = YES;
        GKLocalPlayer* lp = [GKLocalPlayer localPlayer];
        lp.authenticateHandler = ^(UIViewController* vc, NSError* err) {
            if (vc) {
                UIViewController* root = UnityGetGLViewController();
                if (root && !root.presentedViewController) [root presentViewController:vc animated:YES completion:nil];
            }
        };
    });
}

extern "C" bool co_gc_ready()
{
    return [GKLocalPlayer localPlayer].isAuthenticated;
}

extern "C" void co_gc_score(const char* board, long long value)
{
    NSString* b = MGStr(board);
    if (![GKLocalPlayer localPlayer].isAuthenticated) return;
    if (@available(iOS 14.0, *)) {
        [GKLeaderboard submitScore:(NSInteger)value context:0 player:[GKLocalPlayer localPlayer]
                    leaderboardIDs:@[b] completionHandler:^(NSError* e) {}];
    } else {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wdeprecated-declarations"
        GKScore* s = [[GKScore alloc] initWithLeaderboardIdentifier:b];
        s.value = value;
        [GKScore reportScores:@[s] withCompletionHandler:^(NSError* e) {}];
#pragma clang diagnostic pop
    }
}

extern "C" void co_gc_ach(const char* aid, double percent)
{
    NSString* i = MGStr(aid);
    if (![GKLocalPlayer localPlayer].isAuthenticated) return;
    GKAchievement* a = [[GKAchievement alloc] initWithIdentifier:i];
    a.percentComplete = percent;
    a.showsCompletionBanner = NO;    // oyunun kendi rozet bandi var
    [GKAchievement reportAchievements:@[a] withCompletionHandler:^(NSError* e) {}];
}

extern "C" void co_gc_show(int state)
{
    dispatch_async(dispatch_get_main_queue(), ^{
        UIViewController* root = UnityGetGLViewController();
        if (!root) return;
        if (!coGcDelegate) coGcDelegate = [[MGGCDelegate alloc] init];
        GKGameCenterViewController* vc;
        if (@available(iOS 14.0, *)) {
            GKGameCenterViewControllerState st = state == 1 ? GKGameCenterViewControllerStateLeaderboards
                                              : state == 2 ? GKGameCenterViewControllerStateAchievements
                                              : GKGameCenterViewControllerStateDefault;
            vc = [[GKGameCenterViewController alloc] initWithState:st];
        } else {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wdeprecated-declarations"
            vc = [[GKGameCenterViewController alloc] init];
            vc.viewState = state == 2 ? GKGameCenterViewControllerStateAchievements : GKGameCenterViewControllerStateLeaderboards;
#pragma clang diagnostic pop
        }
        vc.gameCenterDelegate = coGcDelegate;
        [root presentViewController:vc animated:YES completion:nil];
    });
}
