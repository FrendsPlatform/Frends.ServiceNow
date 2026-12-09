namespace Frends.ServiceNow.UpdateRecord.Definitions;

using System.Net.Http;

/// <summary>
/// Http Client Factory Interface.
/// </summary>
public interface IHttpClientFactory
{
    /// <summary>
    /// Create client.
    /// </summary>
    /// <param name="options">HTTP client options.</param>
    /// <returns>HttpClient object.</returns>
    HttpClient CreateClient(Options options);
}
