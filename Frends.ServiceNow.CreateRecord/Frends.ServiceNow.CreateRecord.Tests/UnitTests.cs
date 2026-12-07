namespace Frends.ServiceNow.CreateRecord.Tests;

using System;
using System.Threading.Tasks;
using Frends.ServiceNow.CreateRecord.Definitions;
using NUnit.Framework;
using NUnit.Framework.Legacy;

[TestFixture]
internal class UnitTests
{
    private static readonly string BaseUrl = TestEnvironment.GetEnvVar("Frends_ServiceNow_Url");
    private static readonly string OAuthUser = "oauth.user";
    private static readonly string OAuthPass = TestEnvironment.GetEnvVar("Frends_ServiceNow_OAuthPass");
    private static readonly string ClientId = TestEnvironment.GetEnvVar("Frends_ServiceNow_ClientId");
    private static readonly string ClientSecret = TestEnvironment.GetEnvVar("Frends_ServiceNow_ClientSecret");
    private static readonly string BasicUser = "basicauth.user";
    private static readonly string BasicPass = TestEnvironment.GetEnvVar("Frends_ServiceNow_BasicPass");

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
            Format = MessageFormat.JSON,
            Json = @"{""short_description"":""Hello World"",""caller_id"":""oauth.user""}",
            Headers = Array.Empty<Header>(),
        };

        connection = new Connection
        {
            Authentication = Authentication.OAuth,
            Url = BaseUrl + "/api/now/table/incident",
            Token = accessToken,
        };

        options = new Options
        {
            AllowInvalidCertificate = true,
            AllowInvalidResponseContentTypeCharSet = true,
            AutomaticCookieHandling = true,
            ConnectionTimeoutSeconds = 30,
            FollowRedirects = true,
        };
    }

    [Test]
    public async Task ServiceNow_TestOauth()
    {
        var result = await ServiceNow.CreateRecord(input, connection, options, default);
        ClassicAssert.AreEqual(201, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body);
        ClassicAssert.IsTrue(result.Success);
        ClassicAssert.IsNull(result.Error);

        await Helpers.DeleteCreatedRecord($"{connection.Url}/{result.Body.result.sys_id}", accessToken);
    }

    [Test]
    public async Task ServiceNow_TestBasic()
    {
        connection.Authentication = Authentication.Basic;
        connection.Token = null;
        connection.Username = BasicUser;
        connection.Password = BasicPass;
        var result = await ServiceNow.CreateRecord(input, connection, options, default);
        ClassicAssert.AreEqual(201, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body);

        await Helpers.DeleteCreatedRecord($"{connection.Url}/{result.Body.result.sys_id}", accessToken);
    }

    [Test]
    public async Task ServiceNow_TestCreateWithJson()
    {
        var result = await ServiceNow.CreateRecord(input, connection, options, default);
        ClassicAssert.AreEqual(201, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body);

        await Helpers.DeleteCreatedRecord($"{connection.Url}/{result.Body.result.sys_id}", accessToken);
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
        var result = await ServiceNow.CreateRecord(input, connection, options, default);
        ClassicAssert.AreEqual(201, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body);

        await Helpers.DeleteCreatedRecord($"{connection.Url}/{result.Body.result.sys_id}", accessToken);
    }
}
