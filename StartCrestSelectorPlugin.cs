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
                IC.ItemChangerHost.Singleton.ActiveProfile?.Dispose();
                var profile = new IC.ItemChangerProfile(IC.ItemChangerHost.Singleton);
                profile.Modules.Add(new StartCrestReplacementModule(crest));
                profile.Modules.Add(new ICSS.Modules.StartDefModule
                {
                    StartDef = new ICSS.StartDefs.TransitionOffsetStartDef
                    {
                        SceneName = "Tut_02",
                        GateName = "right1",
                    }
                });
            }
        }
    }
}