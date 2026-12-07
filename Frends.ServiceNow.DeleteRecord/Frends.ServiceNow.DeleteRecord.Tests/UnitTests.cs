namespace Frends.ServiceNow.DeleteRecord.Tests;

using System;
using System.Threading.Tasks;
using dotenv.net;
using Frends.ServiceNow.DeleteRecord.Definitions;
using NUnit.Framework;
using NUnit.Framework.Legacy;

[TestFixture]
internal class UnitTests
{
    private static readonly string BaseUrl = GetEnvVar("Frends_ServiceNow_Url");
    private static readonly string OAuthUser = "oauth.user";
    private static readonly string OAuthPass = GetEnvVar("Frends_ServiceNow_OAuthPass");
    private static readonly string ClientId = GetEnvVar("Frends_ServiceNow_ClientId");
    private static readonly string ClientSecret = GetEnvVar("Frends_ServiceNow_ClientSecret");
    private static readonly string BasicUser = "basicauth.user";
    private static readonly string BasicPass = GetEnvVar("Frends_ServiceNow_BasicPass");

    private static bool envLoaded;

    private string accessToken;
    private Input input;
    private Connection connection;
    private Options options;

    [OneTimeSetUp]
    public async Task OnetimeSetup()
    {
        accessToken = await Helpers.GetAccessToken(BaseUrl, ClientId, ClientSecret, OAuthUser, OAuthPass);
    }

    [SetUp]
    public void Setup()
    {
        input = new Input
        {
            Headers = Array.Empty<Header>(),
        };

        connection = new Connection
        {
            Url = BaseUrl + "/api/now/table/incident",
            Authentication = Authentication.OAuth,
            Token = accessToken,
        };

        options = new Options
        {
            AllowInvalidCertificate = true,
            AllowInvalidResponseContentTypeCharSet = true,
            AutomaticCookieHandling = true,
            ConnectionTimeoutSeconds = 30,
            FollowRedirects = true,
            ThrowExceptionOnErrorResponse = true,
        };
    }

    [Test]
    public async Task ServiceNow_DeleteRecord()
    {
        var sys_id = await Helpers.CreateRecord(connection.Url, accessToken);
        connection.Url = connection.Url + $"/{sys_id}";

        var result = await ServiceNow.DeleteRecord(input, connection, options, default);
        ClassicAssert.AreEqual(204, result.StatusCode);
        ClassicAssert.IsTrue(result.Success);
    }

    [Test]
    public async Task ServiceNow_DeleteRecordWithBasicAuth()
    {
        var sys_id = await Helpers.CreateRecord(connection.Url, accessToken);
        connection.Url = connection.Url + $"/{sys_id}";
        connection.Authentication = Authentication.Basic;
        connection.Token = null;
        connection.Username = BasicUser;
        connection.Password = BasicPass;

        var result = await ServiceNow.DeleteRecord(input, connection, options, default);
        ClassicAssert.AreEqual(204, result.StatusCode);
        ClassicAssert.IsTrue(result.Success);
    }

    private static string GetEnvVar(string name)
    {
        if (!envLoaded)
        {
            DotEnv.Load();
            envLoaded = true;
        }

        return Environment.GetEnvironmentVariable(name);
    }
}
