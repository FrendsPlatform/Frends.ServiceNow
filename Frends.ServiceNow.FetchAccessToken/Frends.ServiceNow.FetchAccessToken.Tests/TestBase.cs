namespace Frends.ServiceNow.FetchAccessToken.Tests;

using System;
using dotenv.net;

internal abstract class TestBase
{
    static TestBase()
    {
        DotEnv.Load();
        Url = GetEnvVar("Frends_ServiceNow_Url");
        ClientId = GetEnvVar("Frends_ServiceNow_ClientId");
        ClientSecret = GetEnvVar("Frends_ServiceNow_ClientSecret");
        Password = GetEnvVar("Frends_ServiceNow_OAuthPass");
    }

    protected static string Url { get; }

    protected static string ClientId { get; }

    protected static string ClientSecret { get; }

    protected static string Username => "oauth.user";

    protected static string Password { get; }

    private static string GetEnvVar(string name) => Environment.GetEnvironmentVariable(name) ??
        throw new InvalidOperationException($"Missing required env var: {name}");
}
