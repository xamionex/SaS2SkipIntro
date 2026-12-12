using HarmonyLib;
using ProjectMage.gamestate;
using ProjectMage.loader;

namespace SaS2SkipIntro;

[HarmonyPatch(typeof(GameState), "Update")]
public static class GameStateUpdatePatch
{
    private static bool _logged;

    [HarmonyPrefix]
    public static void Prefix()
    {
        if (!SaS2SkipIntro.Enabled.Value || GameState.state != GameState.STATE_INTRO_LOADING)
            return;

        // The intro animates while the game loads. Jump straight to the final logo so the
        // publisher, engine and logo sequences do not play before the Press Start menu.
        if (LogoDraw.frame < 6f)
            LogoDraw.frame = 6f;

        if (!Loader.isLoadComplete || LogoDraw.complete)
            return;

        // This is the vanilla completion path. Setting complete here lets the state switch
        // below call MenuMgr.InitPressStart in the same frame.
        LogoDraw.complete = true;
        LogoDraw.logoInFrame = 0f;
        if (GameSessionMgr.gameSession != null)
            GameSessionMgr.gameSession.worldWarpOutFrame = 2f;

        if (!_logged)
        {
            _logged = true;
            SaS2SkipIntro.Instance.Log.LogInfo("Skipped the intro, showing the Press Start menu.");
        }
    }
}
