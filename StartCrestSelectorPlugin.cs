using Bep = BepInEx;
using HL = HarmonyLib;
using IC = ItemChanger;
using ICSS = ItemChanger.Silksong;
using DEI = ItemChanger.Silksong.Placements.DefaultEvaItems;
using CG = System.Collections.Generic;
using static System.Linq.Enumerable;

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
        Instance = this;
        ModSettings = new(Config);
        RegisterLocations();
        new HL.Harmony(Id).PatchAll();
    }

    private void RegisterLocations()
    {
    }

    [HL.HarmonyPatch(typeof(UIManager), nameof(UIManager.StartNewGame))]
    private static class StartNewGamePatch
    {
        private static void Prefix()
        {
            var crest = Instance!.ModSettings!.StartCrest;
            if (crest != Crest.Hunter)
            {
                var profile = IC.ItemChangerHost.Singleton.ActiveProfile
                    ?? new(IC.ItemChangerHost.Singleton);
                profile.Modules.Add(new StartCrestReplacementModule() { ReplacementCrest = crest });
                /*profile.Modules.Add(new ICSS.Modules.StartDefModule
                {
                    StartDef = new ICSS.StartDefs.TransitionOffsetStartDef { SceneName = "Tut_04", GateName = "right1" },
                });*/
                var chapelModule = ChapelPermanentOpenModule.ForCrest(crest);
                if (chapelModule != null)
                {
                    profile.Modules.Add(chapelModule);
                }
                var locName = crest switch
                {
                    Crest.Reaper => ICSS.RawData.LocationNames.Crest_of_Reaper,
                    Crest.Beast => ICSS.RawData.LocationNames.Crest_of_Beast,
                    Crest.Wanderer => ICSS.RawData.LocationNames.Crest_of_Wanderer,
                    Crest.Architect => ICSS.RawData.LocationNames.Crest_of_Architect,
                    Crest.Shaman => ICSS.RawData.LocationNames.Crest_of_Shaman,
                    Crest.Witch => ICSS.RawData.LocationNames.Crest_of_Witch,
                    _ => null,
                };
                var finder = IC.ItemChangerHost.Singleton.Finder;
                if (locName != null)
                {
                    var hunter = finder.GetItem(ICSS.RawData.ItemNames.Crest_of_Hunter)!;
                    profile.AddPlacement(finder.GetLocation(locName)!.Wrap().Add(hunter));
                }

                profile.AddPlacement(finder.GetLocation(ICSS.RawData.LocationNames.Start)!.Wrap().Add(finder.GetItem(crest switch
                {
                    Crest.Reaper => ICSS.RawData.ItemNames.Crest_of_Reaper,
                    Crest.Beast => ICSS.RawData.ItemNames.Crest_of_Beast,
                    Crest.Wanderer => ICSS.RawData.ItemNames.Crest_of_Wanderer,
                    Crest.Architect => ICSS.RawData.ItemNames.Crest_of_Architect,
                    Crest.Shaman => ICSS.RawData.ItemNames.Crest_of_Shaman,
                    Crest.Witch => ICSS.RawData.ItemNames.Crest_of_Witch,
                    Crest.Cursed => ICSS.RawData.ItemNames.Crest_of_Cursed_Witch,
                    Crest.Cloakless => ICSS.RawData.ItemNames.Crest_of_Cloakless,
                    _ => throw new System.InvalidOperationException("Hunter Crest not supposed to be set here"),
                })!));
                var pdEdit = profile.Modules.GetOrAdd<ICSS.Modules.PlayerDataEditModule>();
                pdEdit.AddPDEdit(nameof(PlayerData.CurrentCrestID), trueCrestNames[(int)crest]);
                
                var eva = (ICSS.Placements.EvaPlacement)finder.GetLocation(ICSS.RawData.LocationNames.Eva)!.Wrap();
                eva.DefaultItems = DEI.VesticrestBlue | DEI.VesticrestYellow | DEI.Sylphsong;
                var hunter2 = finder.GetItem(ICSS.RawData.ItemNames.Crest_of_Hunter__Upgrade_1)!;
                var hunter3 = finder.GetItem(ICSS.RawData.ItemNames.Crest_of_Hunter__Upgrade_2)!;
                hunter3.AddTag(new IC.Tags.CostTag { Cost = new ICSS.Costs.ToolSlotCost { Amount = 27 }});
                eva.Add(hunter2);
                eva.Add(hunter3);
                profile.AddPlacement(eva);
            }
        }
    }

    private static readonly string[] trueCrestNames = new[]
    {
        "Hunter",
        "Reaper",
        "Wanderer",
        "Warrior",
        "Witch",
        "Toolmaster",
        "Spell",
        "Cursed",
        "Cloakless"
    };
}