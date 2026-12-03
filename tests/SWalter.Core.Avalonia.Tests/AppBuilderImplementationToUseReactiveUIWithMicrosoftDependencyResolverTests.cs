using Avalonia;
using SWalter.Core.Avalonia.AppBuilderImplementations;
using ReactiveUI.Testing;

namespace SWalter.Core.Avalonia.Tests;

// ReSharper disable once InconsistentNaming
public class AppBuilderImplementationToUseReactiveUIWithMicrosoftDependencyResolverTests : AppBuilderTestBase
{
    [Theory, NSubstituteOmitAutoPropertiesTrueAutoData]
    public void Constructor_HasNullGuards(GuardClauseAssertion assertion)
    {
        assertion.Verify(typeof(AppBuilderImplementationToUseReactiveUIWithMicrosoftDependencyResolver<>).GetConstructors());
    }

    [Theory, NSubstituteOmitAutoPropertiesTrueAutoData]
    public void Constructor_ReturnsInterfaceName(AppBuilderImplementationToUseReactiveUIWithMicrosoftDependencyResolver<Application> sut)
    {
        sut.Should().BeAssignableTo<IAppBuilderImplementationToUseReactiveUIWithMicrosoftDependencyResolver>();
    }

    [Theory, NSubstituteOmitAutoPropertiesTrueAutoData]
    public void Methods_HaveNullGuards(GuardClauseAssertion assertion)
    {
        assertion.Verify(typeof(AppBuilderImplementationToUseReactiveUIWithMicrosoftDependencyResolver<>).GetMethods().Where(method => !method.IsAbstract));
    }

    [Fact]
    public Task ValueFor_WithValidActions_CanSetupWithoutStarting()
    {
        return RunAppBuilderTestAsync(() =>
        {
            var sut = new AppBuilderImplementationToUseReactiveUIWithMicrosoftDependencyResolver<TestApp>();

            sut.ValueFor(_ => { }, _ => { }).SetupWithoutStarting();
        });
    }
}