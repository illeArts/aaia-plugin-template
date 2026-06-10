using AAIA.Shared.Contracts.Dev;
using AAIA.Shared.Contracts.Extensions;

namespace Aaia.Plugins.Template;

/// <summary>
/// Entry point for the Template plugin.
/// Rename "Template" to your plugin name throughout the project.
/// </summary>
public sealed class TemplatePlugin
{
    public string Id          => "template-plugin";
    public string DisplayName => "Template Plugin";
    public string Version     => "1.0.0";
    public string Description => "A starting point for AAIA client plugins.";

    private readonly IDevDiagnosticsBus _bus;

    public TemplatePlugin(IDevDiagnosticsBus bus)
    {
        _bus = bus;
    }

    public Task InitialiseAsync()
    {
        _bus.Publish(DevDiagnosticsEvent.Info(
            source:      "template-plugin",
            componentId: "template-plugin",
            message:     "Template plugin initialised"
        ));
        return Task.CompletedTask;
    }

    public Task StopAsync()
    {
        _bus.Publish(DevDiagnosticsEvent.Info(
            source:      "template-plugin",
            componentId: "template-plugin",
            message:     "Template plugin stopped"
        ));
        return Task.CompletedTask;
    }
}
