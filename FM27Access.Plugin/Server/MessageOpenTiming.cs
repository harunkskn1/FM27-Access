namespace FM27Access.Plugin.Server;

internal static class MessageOpenTiming
{
    // Catch ordinary short binds near the next frame without polling four
    // times as often throughout a genuinely slow native transition.
    internal static int PollIntervalMs(long elapsedMs)
        => elapsedMs < 250 ? 25 : 100;

    // Give the native binding enough updates even when composing a large inbox
    // consumes much of the wall-clock budget on the Unity thread.
    internal static bool HasExpired(long elapsedMs, int elapsedFrames)
        => elapsedMs >= 8000 || (elapsedMs >= 2500 && elapsedFrames >= 24);
}
