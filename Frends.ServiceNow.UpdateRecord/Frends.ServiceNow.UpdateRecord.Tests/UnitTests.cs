namespace Frends.ServiceNow.UpdateRecord.Tests;

using System;
using System.Threading.Tasks;
using Frends.ServiceNow.UpdateRecord.Definitions;
using NUnit.Framework;
using NUnit.Framework.Legacy;

[TestFixture]
internal class UnitTests
{
    private static readonly string BaseUrl = Environment.GetEnvironmentVariable("Frends_ServiceNow_Url");
    private static readonly string OAuthUser = "oauth.user";
    private static readonly string OAuthPass = Environment.GetEnvironmentVariable("Frends_ServiceNow_OAuthPass");
    private static readonly string ClientId = Environment.GetEnvironmentVariable("Frends_ServiceNow_ClientId");
    private static readonly string ClientSecret = Environment.GetEnvironmentVariable("Frends_ServiceNow_ClientSecret");
    private static readonly string BasicUser = "basicauth.user";
    private static readonly string BasicPass = Environment.GetEnvironmentVariable("Frends_ServiceNow_BasicPass");

    private string accessToken;
    private Input input;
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
            Url = BaseUrl + "/api/now/table/incident",
            Format = MessageFormat.JSON,
            Json = @"{""short_description"":""Changed description"",""caller_id"":""oauth.user""}",
            Headers = Array.Empty<Header>(),
        };

        options = new Options
        {
            Authentication = Authentication.OAuth,
            Token = accessToken,
            AllowInvalidCertificate = true,
            AllowInvalidResponseContentTypeCharSet = true,
            AutomaticCookieHandling = true,
            ConnectionTimeoutSeconds = 30,
            FollowRedirects = true,
            ThrowExceptionOnErrorResponse = true,
        };
    }

    [Test]
    public async Task ServiceNow_TestChangeShortDescription()
    {
        var sys_id = await Helpers.CreateRecord(input.Url, accessToken);
        input.Url = input.Url + $"/{sys_id}";

        var result = await ServiceNow.UpdateRecord(input, options, default);
        ClassicAssert.AreEqual(200, result.StatusCode);

        var changedDescription = await Helpers.GetShortDescriptionOfRecord(input.Url, accessToken);

        ClassicAssert.AreEqual("Changed description", changedDescription);

        await Helpers.DeleteCreatedRecord(input.Url, accessToken);
    }

    [Test]
    public async Task ServiceNow_TestChangeShortDescriptionBasicAuth()
    {
        var sys_id = await Helpers.CreateRecord(input.Url, accessToken);
        input.Url = input.Url + $"/{sys_id}";

        options.Authentication = Authentication.Basic;
        options.Token = null;
        options.Username = BasicUser;
        options.Password = BasicPass;

        var result = await ServiceNow.UpdateRecord(input, options, default);
        ClassicAssert.AreEqual(200, result.StatusCode);

        var changedDescription = await Helpers.GetShortDescriptionOfRecord(input.Url, accessToken);

        ClassicAssert.AreEqual("Changed description", changedDescription);

        await Helpers.DeleteCreatedRecord(input.Url, accessToken);
    }
}
