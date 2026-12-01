namespace Frends.ServiceNow.UpdateRecord;

using System.Net.Http;
using Frends.ServiceNow.UpdateRecord.Definitions;

internal class HttpClientFactory : IHttpClientFactory
{
    /// <summary>
    /// Creates an HTTP client configured for the task options.
    /// </summary>
    /// <param name="options">HTTP client options.</param>
    /// <returns>The configured HTTP client.</returns>
    public HttpClient CreateClient(Options options)
    {
        var handler = new HttpClientHandler();
        handler.SetHandlerSettingsBasedOnOptions(options);
        return new HttpClient(handler);
    }
}
