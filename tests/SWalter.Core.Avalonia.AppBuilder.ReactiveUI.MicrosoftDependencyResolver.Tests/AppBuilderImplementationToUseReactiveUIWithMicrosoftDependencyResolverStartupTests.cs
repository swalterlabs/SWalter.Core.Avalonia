using Avalonia;
using ReactiveUI.Testing;
using SWalter.Core.Avalonia.AppBuilderImplementations;

namespace SWalter.Core.Avalonia.AppBuilder.ReactiveUI.MicrosoftDependencyResolver.Tests;

public class AppBuilderImplementationToUseReactiveUIWithMicrosoftDependencyResolverStartupTests : AppBuilderTestBase
{
    [Fact]
    public Task ValueFor_WithValidActions_CanSetupWithoutStarting()
    {
        return RunAppBuilderTestAsync(() =>
        {
            var sut = new AppBuilderImplementationToUseReactiveUIWithMicrosoftDependencyResolver<AppBuilderIntegrationTestApp>();
            sut.ValueFor(_ => { }, _ => { }).SetupWithoutStarting();
        });
    }
}

public sealed class AppBuilderIntegrationTestApp : Application;
