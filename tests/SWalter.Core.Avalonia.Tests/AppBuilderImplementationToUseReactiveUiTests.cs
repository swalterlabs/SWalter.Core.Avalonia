using Avalonia;
using ReactiveUI.Builder;
using ReactiveUI.Testing;
using SWalter.Core.Avalonia.AppBuilderImplementations;

namespace SWalter.Core.Avalonia.Tests;

// ReSharper disable once InconsistentNaming
public class AppBuilderImplementationToUseReactiveUITests : AppBuilderTestBase
{
    [Theory, NSubstituteOmitAutoPropertiesTrueAutoData]
    public void Constructor_HasNullGuards(GuardClauseAssertion assertion)
    {
        assertion.Verify(typeof(AppBuilderImplementationToUseReactiveUI<>).GetConstructors());
    }

    [Theory, NSubstituteOmitAutoPropertiesTrueAutoData]
    public void Constructor_ReturnsInterfaceName(AppBuilderImplementationToUseReactiveUI<Application> sut)
    {
        sut.Should().BeAssignableTo<IAppBuilderImplementationToUseReactiveUI>();
    }

    [Theory, NSubstituteOmitAutoPropertiesTrueAutoData]
    public void Methods_HaveNullGuards(GuardClauseAssertion assertion)
    {
        assertion.Verify(typeof(AppBuilderImplementationToUseReactiveUI<>).GetMethods().Where(method => !method.IsAbstract));
    }

    [Theory, NSubstituteOmitAutoPropertiesTrueAutoData]
    public void ValueFor_WithNullAction_ThrowsArgumentNullException(AppBuilderImplementationToUseReactiveUI<Application> sut)
    {
        var act = () => sut.ValueFor(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Theory, NSubstituteOmitAutoPropertiesTrueAutoData]
    public void ValueFor_WithValidAction_ReturnsAppBuilder(AppBuilderImplementationToUseReactiveUI<Application> sut)
    {
        Action<ReactiveUIBuilder> action = _ => { };

        var result = sut.ValueFor(action);

        result.Should().NotBeNull();
    }

    [Fact]
    public Task ValueFor_WithValidActions_CanSetupWithoutStarting()
    {
        return RunAppBuilderTestAsync(() =>
                                      {
                                          var sut = new AppBuilderImplementationToUseReactiveUI<TestApp>();

                                          sut.ValueFor(_ => { }).SetupWithoutStarting();
                                      });
    }
}