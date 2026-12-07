namespace Frends.ServiceNow.UpdateRecord.Tests;

using System;
using System.Threading.Tasks;
using Frends.ServiceNow.UpdateRecord.Definitions;
using NUnit.Framework;
using NUnit.Framework.Legacy;

[TestFixture]
internal class UnitTests : TestBase
{
    private static readonly string OAuthUser = "oauth.user";
    private static readonly string BasicUser = "basicauth.user";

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
            Url = BaseUrl + "/api/now/table/incident",
            Format = MessageFormat.JSON,
            Json = @"{""short_description"":""Changed description"",""caller_id"":""oauth.user""}",
            Headers = Array.Empty<Header>(),
        };

        connection = new Connection { Authentication = Authentication.OAuth, Token = accessToken };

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
    public async Task ServiceNow_TestChangeShortDescription()
    {
        var sys_id = await Helpers.CreateRecord(input.Url, accessToken);
        input.Url = input.Url + $"/{sys_id}";

        var result = await ServiceNow.UpdateRecord(input, connection, options, default);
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

        connection.Authentication = Authentication.Basic;
        connection.Token = null;
        connection.Username = BasicUser;
        connection.Password = BasicPass;

        var result = await ServiceNow.UpdateRecord(input, connection, options, default);
        ClassicAssert.AreEqual(200, result.StatusCode);

        var changedDescription = await Helpers.GetShortDescriptionOfRecord(input.Url, accessToken);

        ClassicAssert.AreEqual("Changed description", changedDescription);

        await Helpers.DeleteCreatedRecord(input.Url, accessToken);
    }
}
