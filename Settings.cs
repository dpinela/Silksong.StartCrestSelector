using BepConfig = BepInEx.Configuration;

namespace Silksong.StartCrestSelector;

internal class Settings
{
    private BepConfig.ConfigEntry<Crest> _StartCrest;

    public Crest StartCrest => _StartCrest.Value;

    public Settings(BepConfig.ConfigFile config)
    {
        _StartCrest = config.Bind("", "StartCrest", Crest.Hunter, "");
    }
}
