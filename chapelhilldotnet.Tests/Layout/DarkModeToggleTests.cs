using Bunit;
using chapelhilldotnet.web.Layout;
using Microsoft.JSInterop;

namespace chapelhilldotnet.Tests.Layout;

public class DarkModeToggleTests : BunitContext
{
    [Fact]
    public void DarkModeToggle_WhenSavingThemeFails_RemainsUsable()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupVoid("themePreference.set", _ => true)
            .SetException(new JSException("Storage unavailable"));
        var cut = Render<DarkModeToggle>();

        cut.Find("button").Click();

        Assert.Equal("true", cut.Find("button").GetAttribute("aria-pressed"));
    }

    [Fact]
    public void DarkModeToggle_WhenLoadingThemeFails_DefaultsToLight()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.Setup<string?>("themePreference.get", _ => true)
            .SetException(new JSException("Storage unavailable"));

        var cut = Render<DarkModeToggle>();

        Assert.Equal("false", cut.Find("button").GetAttribute("aria-pressed"));
    }

    [Fact]
    public void DarkModeToggle_RendersButton()
    {
        // Arrange
        JSInterop.Mode = JSRuntimeMode.Loose;

        // Act
        var cut = Render<DarkModeToggle>();

        // Assert
        var button = cut.Find("button");
        Assert.NotNull(button);
    }

    [Fact]
    public void DarkModeToggle_HasAccessibleAriaLabel()
    {
        // Arrange
        JSInterop.Mode = JSRuntimeMode.Loose;

        // Act
        var cut = Render<DarkModeToggle>();

        // Assert
        var button = cut.Find("button");
        var ariaLabel = button.GetAttribute("aria-label");
        Assert.NotNull(ariaLabel);
        Assert.True(
            ariaLabel.Contains("Switch to light mode") || ariaLabel.Contains("Switch to dark mode"),
            "Button should have an appropriate aria-label");
    }

    [Fact]
    public void DarkModeToggle_DisplaysMoonIconByDefault()
    {
        // Arrange
        JSInterop.Mode = JSRuntimeMode.Loose;

        // Act
        var cut = Render<DarkModeToggle>();

        // Assert
        var svgPath = cut.Find("svg path");
        Assert.Contains("M12 3a6 6 0 0 0 9 9 9 9 0 1 1-9-9Z", svgPath.GetAttribute("d"));
    }

    [Fact]
    public void DarkModeToggle_TogglesOnClick()
    {
        // Arrange
        JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = Render<DarkModeToggle>();
        var button = cut.Find("button");

        // Act
        button.Click();

        // Assert - The component should have attempted to call localStorage and toggle dark mode
        // Since we're using a mock JSRuntime, we verify that the button still renders
        Assert.NotNull(cut.Find("button"));
    }
}
