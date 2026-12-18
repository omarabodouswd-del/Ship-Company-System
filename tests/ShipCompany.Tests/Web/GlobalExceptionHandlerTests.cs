using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using ShipCompany.Web.Middleware;

namespace ShipCompany.Tests.Web;

public class GlobalExceptionHandlerTests
{
    [Fact]
    public async Task TryHandleAsync_RedirectsHtmlRequests_ToErrorPage()
    {
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var handled = await handler.TryHandleAsync(context, new InvalidOperationException("boom"), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status302Found, context.Response.StatusCode);
        Assert.Equal("/Home/Error", context.Response.Headers.Location.ToString());
    }

    [Fact]
    public async Task TryHandleAsync_ReturnsProblemDetails_ForJsonRequests()
    {
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);
        var context = new DefaultHttpContext();
        context.Request.Headers.Accept = "application/json";
        var body = new MemoryStream();
        context.Response.Body = body;

        var handled = await handler.TryHandleAsync(context, new InvalidOperationException("boom"), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        body.Position = 0;
        var payload = await new StreamReader(body).ReadToEndAsync();
        Assert.Contains("An unexpected error occurred.", payload);
    }
}
