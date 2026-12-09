namespace Frends.ServiceNow.FetchAccessToken;

using System.Net.Http;
using Frends.ServiceNow.FetchAccessToken.Definitions;

/// <summary>
/// Default factory creating <see cref="HttpClient"/> instances based on task options.
/// </summary>
internal class HttpClientFactory : IHttpClientFactory
{
    /// <summary>
    /// Creates a client configured according to the given options.
    /// </summary>
    /// <param name="options">Task options used to configure the client.</param>
    /// <returns>Configured HttpClient object.</returns>
    public HttpClient CreateClient(Options options)
    {
        var handler = new HttpClientHandler();
        handler.SetHandlerSettingsBasedOnOptions(options);
        return new HttpClient(handler);
    }
}
