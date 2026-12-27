using Road;
using Murder;
using Road.Core;
using Road.Core.Graphics;
using Wayfinder.API;
using HarmonyLib;

namespace XfntyMods
{
    public class NeverWait : WayfinderMod
    {
        public override string ID => "xfnty.NoIntro";
        public override string Name => "No Intro";
        public override string Description => "Skips intro video";
        public override string Version => "1.0.0";
        public override string Author => "xfnty";

        private Harmony _harmony;

        public NeverWait()
        {
            _harmony = new Harmony(ID);
        }

        public override void Start()
        {
            _harmony.PatchAll();
        }

        public override void Stop()
        {
            _harmony.UnpatchAll(_harmony.Id);
        }
    }

    [HarmonyPatch(typeof(FakeLoadingWorld), "BeforeFirstDraw")]
    public static class FakeLoadingWorld_BeforeFirstDraw_Patch
    {
        static bool Prefix(
            RoadRenderContext render,
            ref bool ____initialized,
            ref float ____startedShowingLoading,
            ref float ____startedAt
        )
        {
            if (Game.Data.CustomGameShaders[0] != null)
            {
                render.AddPaletteLayer(
                    10,
                    new PaletteLayer(
                        "Default From Loading",
                        new SinglePalette("palette_night"),
                        PaletteTarget.Main,
                        0.5f
                    )
                );
            }
            ____initialized = true;
            ____startedShowingLoading = ____startedAt = Game.NowUnscaled;
            return false;
        }
    }
}
