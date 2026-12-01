namespace Frends.ServiceNow.GetRecord;

using System.Net.Http;
using Frends.ServiceNow.GetRecord.Definitions;

/// <summary>
/// Creates HTTP clients configured for ServiceNow requests.
/// </summary>
internal class HttpClientFactory : IHttpClientFactory
{
    /// <summary>
    /// Creates an HTTP client using the specified request options.
    /// </summary>
    /// <param name="options">HTTP client configuration.</param>
    /// <returns>A configured HTTP client.</returns>
    public HttpClient CreateClient(Options options)
    {
        var handler = new HttpClientHandler();
        handler.SetHandlerSettingsBasedOnOptions(options);
        return new HttpClient(handler);
    }
}
