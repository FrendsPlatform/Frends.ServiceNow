namespace Frends.ServiceNow.FetchAccessToken.Definitions;

using System.Net.Http;

/// <summary>
/// Http Client Factory Interface
/// </summary>
public interface IHttpClientFactory
{
    /// <summary>
    /// Create client
    /// </summary>
    /// <param name="options">Task options used to configure the client.</param>
    /// <returns>HttpClient object</returns>
    HttpClient CreateClient(Options options);
}
