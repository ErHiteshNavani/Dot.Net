using Arithmetic.Api;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Arithmetic.Tests;

public class ArgumentExceptionHandlerTests
{
    private readonly ArgumentExceptionHandler _handler = new(NullLogger<ArgumentExceptionHandler>.Instance);

    [Fact]
    public async Task TryHandleAsync_ArgumentException_Returns400()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        context.RequestServices = new EmptyServices();

        var handled = await _handler.TryHandleAsync(context, new ArgumentException("bad"), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
    }

    [Fact]
    public async Task TryHandleAsync_OtherException_IsNotHandled()
    {
        var handled = await _handler.TryHandleAsync(new DefaultHttpContext(), new InvalidOperationException(), CancellationToken.None);

        Assert.False(handled);
    }

    private sealed class EmptyServices : IServiceProvider
    {
        public object? GetService(Type serviceType)
        {
            ArgumentNullException.ThrowIfNull(serviceType);
            return null;
        }
    }
}
