namespace Frends.ServiceNow.CreateRecord.Tests;

using System;
using System.Threading.Tasks;
using Frends.ServiceNow.CreateRecord.Definitions;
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
            Json = @"{""short_description"":""Hello World"",""caller_id"":""oauth.user""}",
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
    public async Task ServiceNow_TestOauth()
    {
        var result = await ServiceNow.CreateRecord(input, options, default);
        ClassicAssert.AreEqual(201, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body);
        ClassicAssert.IsTrue(result.Success);
        ClassicAssert.IsNull(result.Error);

        await Helpers.DeleteCreatedRecord($"{input.Url}/{result.Body.result.sys_id}", accessToken);
    }

    [Test]
    public async Task ServiceNow_TestBasic()
    {
        options.Authentication = Authentication.Basic;
        options.Token = null;
        options.Username = BasicUser;
        options.Password = BasicPass;
        var result = await ServiceNow.CreateRecord(input, options, default);
        ClassicAssert.AreEqual(201, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body);

        await Helpers.DeleteCreatedRecord($"{input.Url}/{result.Body.result.sys_id}", accessToken);
    }

    [Test]
    public async Task ServiceNow_TestCreateWithJson()
    {
        var result = await ServiceNow.CreateRecord(input, options, default);
        ClassicAssert.AreEqual(201, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body);

        await Helpers.DeleteCreatedRecord($"{input.Url}/{result.Body.result.sys_id}", accessToken);
    }

    [Test]
    public async Task ServiceNow_TestCreateWithXml()
    {
        input.Format = MessageFormat.XML;
        input.Xml = @"
<request>
    <entry>
        <short_description>Hello World</short_description>
        <caller_id>oauth.user</caller_id>
    </entry>
</request>";
        input.Headers = new Header[]
            {
                new Header { Name = "Content-Type", Value = "application/xml" },
            };
        var result = await ServiceNow.CreateRecord(input, options, default);
        ClassicAssert.AreEqual(201, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body);

        await Helpers.DeleteCreatedRecord($"{input.Url}/{result.Body.result.sys_id}", accessToken);
    }
}
