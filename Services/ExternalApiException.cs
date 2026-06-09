namespace AtendenteWhatssApp.Services;

public sealed class ExternalApiException : Exception
{
    public ExternalApiException(int statusCode, string responseBody)
        : base(CreateMessage(statusCode, responseBody))
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }

    public int StatusCode { get; }

    public string ResponseBody { get; }

    private static string CreateMessage(int statusCode, string responseBody)
    {
        var message = $"External API returned status code {statusCode}.";
        return string.IsNullOrWhiteSpace(responseBody)
            ? message
            : $"{message} ResponseBody={responseBody}";
    }
}
