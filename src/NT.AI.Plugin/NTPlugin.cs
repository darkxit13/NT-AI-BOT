using CounterStrikeSharp.API.Core;
using Microsoft.Extensions.Logging;

namespace NT.AI.Plugin;

/// <summary>
/// Initial server-side integration proof.
/// This first version only confirms that CounterStrikeSharp can load the plugin.
/// It does not control native bots or read team chat yet.
/// </summary>
public sealed class NTPlugin : BasePlugin
{
    public override string ModuleName => "NT AI BOT";
    public override string ModuleVersion => "0.1.0";
    public override string ModuleAuthor => "Núcleo Tático";
    public override string ModuleDescription =>
        "Experimental NT AI BOT server integration.";

    public override void Load(bool hotReload)
    {
        Logger.LogInformation(
            "NT AI BOT plugin loaded. Hot reload: {HotReload}",
            hotReload);
    }
}
