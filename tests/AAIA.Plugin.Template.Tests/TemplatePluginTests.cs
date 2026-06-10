using AAIA.Shared.Contracts.Dev;
using Aaia.Plugins.Template;
using Xunit;

namespace AAIA.Plugin.Template.Tests;

public class TemplatePluginTests
{
    private readonly TemplatePlugin _sut = new(NullDevDiagnosticsBus.Instance);

    [Fact]
    public async Task InitialiseAsync_DoesNotThrow()
    {
        await _sut.InitialiseAsync();
    }

    [Fact]
    public async Task StopAsync_DoesNotThrow()
    {
        await _sut.StopAsync();
    }
}
