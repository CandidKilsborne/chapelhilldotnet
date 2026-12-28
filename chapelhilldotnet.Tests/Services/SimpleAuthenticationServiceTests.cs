using chapelhilldotnet.web.Services;
using Bunit;
using Microsoft.JSInterop;
using Moq;

namespace chapelhilldotnet.Tests.Services;

public class SimpleAuthenticationServiceTests
{
    [Fact]
    public async Task LoginAsync_WhenBrowserStorageFails_DoesNotSetAuthenticationToken()
    {
        using var context = new BunitContext();
        var storage = context.JSInterop.SetupVoid("localStorage.setItem", _ => true);
        storage.SetException(new JSException("Storage unavailable"));
        var service = new SimpleAuthenticationService(context.JSInterop.JSRuntime);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.LoginAsync("admin", "Chapel2024!"));

        Assert.IsType<JSException>(error.InnerException);
        Assert.Equal("currentUser", Assert.Single(storage.Invocations).Arguments[0]);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsTrue()
    {
        // Arrange
        var mockJsRuntime = new Mock<IJSRuntime>();
        var service = new SimpleAuthenticationService(mockJsRuntime.Object);

        // Act
        var result = await service.LoginAsync("admin", "Chapel2024!");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidUsername_ReturnsFalse()
    {
        // Arrange
        var mockJsRuntime = new Mock<IJSRuntime>();
        var service = new SimpleAuthenticationService(mockJsRuntime.Object);

        // Act
        var result = await service.LoginAsync("wronguser", "Chapel2024!");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ReturnsFalse()
    {
        // Arrange
        var mockJsRuntime = new Mock<IJSRuntime>();
        var service = new SimpleAuthenticationService(mockJsRuntime.Object);

        // Act
        var result = await service.LoginAsync("admin", "wrongpassword");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task LoginAsync_WithEmptyCredentials_ReturnsFalse()
    {
        // Arrange
        var mockJsRuntime = new Mock<IJSRuntime>();
        var service = new SimpleAuthenticationService(mockJsRuntime.Object);

        // Act
        var result = await service.LoginAsync("", "");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task LoginAsync_WithNullPassword_ReturnsFalse()
    {
        // Arrange
        var mockJsRuntime = new Mock<IJSRuntime>();
        var service = new SimpleAuthenticationService(mockJsRuntime.Object);

        // Act
        var result = await service.LoginAsync("admin", null!);

        // Assert
        Assert.False(result);
    }
}
