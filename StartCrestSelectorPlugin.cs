using Bep = BepInEx;
using HL = HarmonyLib;
using IC = ItemChanger;
using ICSS = ItemChanger.Silksong;

namespace Silksong.StartCrestSelector;

[Bep.BepInAutoPlugin(id: "silk.song.startcrestselector", "StartCrestSelector", "1.0.0")]
[Bep.BepInDependency("io.github.silksong.itemchanger")]
public partial class StartCrestSelectorPlugin : Bep.BaseUnityPlugin
{
    static internal StartCrestSelectorPlugin? Instance;

    internal static void LogInfo(string s)
    {
        Instance!.Logger.LogInfo(s);
    }

    internal Settings? ModSettings;

    private void Awake()
    {   
        ModSettings = new(Config);
        Instance = this;
        new HL.Harmony(Id).PatchAll();
    }

    [HL.HarmonyPatch(typeof(UIManager), nameof(UIManager.StartNewGame))]
    private static class StartNewGamePatch
    {
        private static void Prefix()
        {
            var crest = Instance!.ModSettings!.StartCrest;
            if (crest != Crest.Hunter)
            {
                LogInfo("Setting up profile");
                var profile = IC.ItemChangerHost.Singleton.ActiveProfile
                    ?? new(IC.ItemChangerHost.Singleton);
                profile.Modules.Add(new StartCrestReplacementModule() { ReplacementCrest = crest });
                var chapelModule = ChapelPermanentOpenModule.ForCrest(crest);
                if (chapelModule != null)
                {
                    profile.Modules.Add(chapelModule);
                }
            }
        }
    }
}