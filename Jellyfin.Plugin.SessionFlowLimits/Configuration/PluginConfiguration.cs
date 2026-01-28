using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.SessionFlowLimits.Configuration;

/// <summary>
/// Plugin configuration.
/// </summary>
public class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>
    /// Gets or sets the maximum number of concurrent playbacks per user.
    /// </summary>
    public int MaxConcurrentPlaybacks { get; set; } = 1;
}
