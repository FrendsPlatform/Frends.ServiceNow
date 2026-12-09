namespace Frends.ServiceNow.FetchAccessToken;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Net.Http;
using System.Runtime.Caching;
using System.Threading;
using System.Threading.Tasks;
using Frends.ServiceNow.FetchAccessToken.Definitions;
using Frends.ServiceNow.FetchAccessToken.Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>
/// Main class of the Task.
/// </summary>
public static class ServiceNow
{
    private static readonly IHttpClientFactory ClientFactory = new HttpClientFactory();
    private static readonly ObjectCache ClientCache = MemoryCache.Default;
    private static readonly CacheItemPolicy CachePolicy = new CacheItemPolicy() { SlidingExpiration = TimeSpan.FromHours(1) };

    /// <summary>
    /// Frends Task for fetching access token for ServiceNow instance.
    /// [Documentation](https://tasks.frends.com/tasks/frends-tasks/Frends.ServiceNow.FetchAccessToken).
    /// </summary>
    /// <param name="input">Input parameters.</param>
    /// <param name="connection">Connection parameters.</param>
    /// <param name="options">Options parameters.</param>
    /// <param name="cancellationToken">Cancellation token given by Frends.</param>
    /// <returns>object { bool Success, dynamic Body, int StatusCode, object Error { string Message, Exception AdditionalInfo } }</returns>
    public static async Task<Result> FetchAccessToken([PropertyTab] Input input, [PropertyTab] Connection connection, [PropertyTab] Options options, CancellationToken cancellationToken)
    {
        try
        {
            var httpClient = GetHttpClientForOptions(options);

            FormUrlEncodedContent content = GetHttpContent(connection);

            using var responseMessage = await GetHttpRequestResponseAsync(
                    httpClient,
                    $"{input.Url}/oauth_token.do",
                    content,
                    cancellationToken)
                .ConfigureAwait(false);

            var rBody = TryParseRequestStringResultAsJToken(await responseMessage.Content
                .ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false));

            if (!responseMessage.IsSuccessStatusCode && options.ThrowExceptionOnErrorResponse)
            {
                throw new WebException(
                    $"Request to '{input.Url}' failed with status code {(int)responseMessage.StatusCode}. Response body: {rBody}");
            }

            return new Result
            {
                Success = responseMessage.IsSuccessStatusCode,
                Body = rBody,
                StatusCode = (int)responseMessage.StatusCode,
                Error = null,
            };
        }
        catch (Exception ex)
        {
            return ex.Handle(options);
        }
    }

    internal static object TryParseRequestStringResultAsJToken(string response)
    {
        try
        {
            return string.IsNullOrWhiteSpace(response) ? new JValue(string.Empty) : JToken.Parse(response);
        }
        catch (JsonReaderException)
        {
            throw new JsonReaderException($"Unable to read response message as json: {response}");
        }
    }

    private static FormUrlEncodedContent GetHttpContent(Connection connection)
    {
        FormUrlEncodedContent content;

        switch (connection.GrantType)
        {
            case GrantType.Password:
                content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", connection.GrantType.ToString().ToLower()),
                    new KeyValuePair<string, string>("client_id", connection.ClientId),
                    new KeyValuePair<string, string>("client_secret", connection.ClientSecret),
                    new KeyValuePair<string, string>("username", connection.Username),
                    new KeyValuePair<string, string>("password", connection.Password),
                });
                break;
            case GrantType.Refresh_token:
                content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", connection.GrantType.ToString().ToLower()),
                    new KeyValuePair<string, string>("client_id", connection.ClientId),
                    new KeyValuePair<string, string>("refresh_token", connection.RefreshToken),
                    new KeyValuePair<string, string>("client_secret", connection.ClientSecret),
                });
                break;
            default:
                var properties = new List<KeyValuePair<string, string>>();
                foreach (var property in connection.Properties)
                    properties.Add(new KeyValuePair<string, string>(property.Name, property.Value));
                content = new FormUrlEncodedContent(properties);
                break;
        }

        content.Headers.Clear();
        content.Headers.Add("Content-Type", "application/x-www-form-urlencoded");

        return content;
    }

    private static async Task<HttpResponseMessage> GetHttpRequestResponseAsync(
            HttpClient httpClient,
            string url,
            FormUrlEncodedContent content,
            CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var request = new HttpRequestMessage(new HttpMethod("POST"), new Uri(url))
        {
            Content = content,
        };

        HttpResponseMessage response;
        try
        {
            response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
        catch (TaskCanceledException canceledException)
        {
            if (cancellationToken.IsCancellationRequested)
                throw;

            // Cancellation is from inside of the request, mostly likely a timeout
            throw new ArgumentException("HttpRequest was canceled, most likely due to a timeout.", canceledException);
        }

        return response;
    }

    private static HttpClient GetHttpClientForOptions(Options options)
    {
        var cacheKey = GetHttpClientCacheKey(options);

        if (ClientCache.Get(cacheKey) is HttpClient httpClient)
            return httpClient;

        httpClient = ClientFactory.CreateClient(options);
        httpClient.SetDefaultRequestHeadersBasedOnOptions(options);

        ClientCache.Add(cacheKey, httpClient, CachePolicy);

        return httpClient;
    }

    private static string GetHttpClientCacheKey(Options options)
    {
        // Includes everything except for options.Token, which is used on request level, not http client level
        return $"{options.ConnectionTimeoutSeconds}"
               + $":{options.FollowRedirects}:{options.AllowInvalidCertificate}:{options.AllowInvalidResponseContentTypeCharSet}"
               + $":{options.ThrowExceptionOnErrorResponse}:{options.AutomaticCookieHandling}";
    }
}
