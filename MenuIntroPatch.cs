using HarmonyLib;
using ProjectMage.gamestate;
using ProjectMage.loader;

namespace SaS2SkipIntro;

[HarmonyPatch(typeof(MenuMgr), nameof(MenuMgr.InitPressStart))]
public static class MenuIntroPatch
{
    // The first call is the launch, which the other setting covers. Every later call is a return from in game.
    private static bool _launched;

    [HarmonyPostfix]
    public static void Postfix()
    {
        if (_launched && SaS2SkipIntro.SkipMainMenuIntro.Value)
            LogoDraw.logoInFrame = 10f;

        _launched = true;
    }
}
