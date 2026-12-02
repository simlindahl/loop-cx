namespace LoopCx;

internal static class LaunchWordmark
{
    private static bool firstUiOpened;
    private static bool animateFirstWindow;

    internal static bool PrepareMain(bool fromLauncher)
    {
        animateFirstWindow = !firstUiOpened && fromLauncher && RunService.Snapshot is null
            && AndroidMotionPreference.Current is false;
        MarkUiOpened();

        return animateFirstWindow;
    }

    internal static void MarkUiOpened()
    {
        firstUiOpened = true;
    }

    internal static string TakeStartPath()
    {
        var animate = animateFirstWindow;
        animateFirstWindow = false;

        return animate ? "/?launch-wordmark=1" : "/";
    }
}
