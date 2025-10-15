using BIE = BepInEx;

namespace Silksong.StartCrestSelector;

// TODO - adjust the plugin guid as needed
[BIE.BepInAutoPlugin(id: "silk.song.start.crest.selector", "StartCrestSelector", "1.0.0")]
public partial class StartCrestSelectorPlugin : BIE.BaseUnityPlugin
{
    private void Awake()
    {
        // Put your initialization logic here
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }
}