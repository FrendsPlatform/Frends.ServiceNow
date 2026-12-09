namespace Frends.ServiceNow.CreateRecord.Tests;

using System;
using dotenv.net;

internal static class TestEnvironment
{
    static TestEnvironment()
    {
        DotEnv.Load();
    }

    public static string GetEnvVar(string name) => Environment.GetEnvironmentVariable(name) ??
                                                   throw new InvalidOperationException($"Missing required env var: {name}");
}
