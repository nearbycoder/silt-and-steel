// A small host for the precompiled Silt & Steel player. Both the framework
// and the three SDK-specific data files are selected by Xcode at build time.
#import <Foundation/Foundation.h>

@protocol GannetPlayer <NSObject>
+ (instancetype)getInstance;
- (void)runUIApplicationMainWithArgc:(int)argc argv:(char *[])argv;
@end

int main(int argc, char *argv[]) {
    @autoreleasepool {
        NSURL *url = [NSBundle.mainBundle.privateFrameworksURL
            URLByAppendingPathComponent:@"UnityFramework.framework" isDirectory:YES];
        NSBundle *framework = [NSBundle bundleWithURL:url];
        NSError *error = nil;
        if (![framework loadAndReturnError:&error]) {
            NSLog(@"Unable to load Silt & Steel at %@ (%@)", url, error);
            return EXIT_FAILURE;
        }
        Class<GannetPlayer> entry = (Class<GannetPlayer>)framework.principalClass;
        if (![entry respondsToSelector:@selector(getInstance)]) {
            NSLog(@"The Unity player is missing its entry point.");
            return EXIT_FAILURE;
        }
        id<GannetPlayer> runtime = [entry getInstance];
        [runtime runUIApplicationMainWithArgc:argc argv:argv];
    }
    return EXIT_SUCCESS;
}
