namespace Frends.ServiceNow.UpdateRecord.Tests;

using System;
using dotenv.net;

internal abstract class TestBase
{
    internal TestBase()
    {
        DotEnv.Load();
        BaseUrl = GetEnvVar("Frends_ServiceNow_Url");
        OAuthPass = GetEnvVar("Frends_ServiceNow_OAuthPass");
        ClientId = GetEnvVar("Frends_ServiceNow_ClientId");
        ClientSecret = GetEnvVar("Frends_ServiceNow_ClientSecret");
        BasicPass = GetEnvVar("Frends_ServiceNow_BasicPass");
    }

    protected string BaseUrl { get; }

    protected string OAuthPass { get; }

    protected string ClientId { get; }

    protected string ClientSecret { get; }

    protected string BasicPass { get; }

    private static string GetEnvVar(string name) => Environment.GetEnvironmentVariable(name) ??
                                                    throw new InvalidOperationException(
                                                        $"Missing required env var: {name}");
}
