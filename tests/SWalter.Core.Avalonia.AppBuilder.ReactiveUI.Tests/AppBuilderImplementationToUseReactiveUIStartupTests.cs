using Avalonia;
using ReactiveUI.Testing;
using SWalter.Core.Avalonia.AppBuilderImplementations;

namespace SWalter.Core.Avalonia.AppBuilder.ReactiveUI.Tests;

public class AppBuilderImplementationToUseReactiveUIStartupTests : AppBuilderTestBase
{
    [Fact]
    public Task ValueFor_WithValidActions_CanSetupWithoutStarting()
    {
        return RunAppBuilderTestAsync(() =>
        {
            var sut = new AppBuilderImplementationToUseReactiveUI<AppBuilderIntegrationTestApp>();
            sut.ValueFor(_ => { }).SetupWithoutStarting();
        });
    }
}

public sealed class AppBuilderIntegrationTestApp : Application;
