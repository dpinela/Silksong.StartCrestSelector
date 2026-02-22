using Bep = BepInEx;
using HL = HarmonyLib;
using IC = ItemChanger;
using ICSS = ItemChanger.Silksong;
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
        CG.List<IC.Locations.Location> locs = [
            new CrestCorpseLocation()
            {
                SceneName = "Chapel_Wanderer",
                Name = ICSS.RawData.LocationNames.Crest_of_Wanderer,
            },
            new CrestCorpseLocation()
            {
                SceneName = "Greymoor_20c",
                Name = ICSS.RawData.LocationNames.Crest_of_Reaper,
            },
            new CrestCorpseLocation()
            {
                SceneName = "Ant_19",
                Name = ICSS.RawData.LocationNames.Crest_of_Beast,
            },
            new CrestCorpseLocation()
            {
                SceneName = "Under_20",
                Name = ICSS.RawData.LocationNames.Crest_of_Architect,
            },
            new CrestCorpseLocation()
            {
                SceneName = "Tut_05",
                Name = ICSS.RawData.LocationNames.Crest_of_Shaman,
            },
            new YarnabyLocation()
            {
                SceneName = "Belltown_Room_doctor",
                Name = ICSS.RawData.LocationNames.Crest_of_Witch,
            },
        ];
        var sheet = new IC.FinderSheet<IC.Locations.Location>(locs.ToDictionary(loc => loc.Name), 0);
        IC.ItemChangerHost.Singleton.Finder.DefineLocationSheet(sheet);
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
                profile.Modules.Add(new ICSS.Modules.StartDefModule
                {
                    StartDef = new ICSS.StartDefs.TransitionOffsetStartDef { SceneName = "Tut_04", GateName = "right1" },
                });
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
                if (locName != null)
                {
                    var finder = IC.ItemChangerHost.Singleton.Finder;
                    var hunter = finder.GetItem(ICSS.RawData.ItemNames.Crest_of_Hunter)!;
                    profile.AddPlacement(finder.GetLocation(locName)!.Wrap().Add(hunter));
                }
            }
        }
    }
}