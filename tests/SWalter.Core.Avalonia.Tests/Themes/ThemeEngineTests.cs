using Avalonia.Controls;
using SWalter.Core.Avalonia.Themes;
using SWalter.Testing.Avalonia;

namespace SWalter.Core.Avalonia.Tests.Themes;

public class ThemeEngineTests : AvaloniaTestBase<TestApp>
{
    [Theory, NSubstituteOmitAutoPropertiesTrueAutoData]
    public void Constructor_HasNullGuards(GuardClauseAssertion assertion)
    {
        assertion.Verify(typeof(ThemeEngine).GetConstructors());
    }

    [Theory, NSubstituteOmitAutoPropertiesTrueAutoData]
    public void Methods_HaveNullGuards(GuardClauseAssertion assertion)
    {
        assertion.Verify(typeof(ThemeEngine).GetMethods()
            .Where(method => !method.IsAbstract)
            .Where(method => method.GetParameters().All(parameter => parameter.ParameterType != typeof(Window))));
    }

    [Fact]
    public void Methods_WithNullWindow_ThrowArgumentNullException()
    {
        Action[] methods =
        [
            () => ThemeEngine.SetPlatformSpecificVisualEffects(null!),
            () => ThemeEngine.SetWindowSize(null!, false),
            () => ThemeEngine.HandleOsDependentTitleBar(null!),
            () => ThemeEngine.ApplyThemeToWindow(null!, false)
        ];

        foreach (var method in methods)
        {
            method.Should().Throw<ArgumentNullException>().WithParameterName("window");
        }
    }
}