using AtendenteWhatssApp.Services;

namespace AtendenteWhatssApp.Tests;

public sealed class ExternalApiExceptionTests
{
    [Fact]
    public void MessageIncludesResponseBody()
    {
        var exception = new ExternalApiException(
            400,
            """{"code":63016,"message":"Sender is not enabled"}""");

        Assert.Contains("External API returned status code 400.", exception.Message);
        Assert.Contains("""ResponseBody={"code":63016,"message":"Sender is not enabled"}""", exception.Message);
    }
}
