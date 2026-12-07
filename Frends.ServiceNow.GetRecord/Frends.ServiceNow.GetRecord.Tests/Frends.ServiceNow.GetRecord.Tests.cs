namespace Frends.ServiceNow.GetRecord.Tests;

using System;
using System.Threading.Tasks;
using Frends.ServiceNow.GetRecord.Definitions;
using NUnit.Framework;
using NUnit.Framework.Legacy;

/// <summary>
/// Test class.
/// </summary>
[TestFixture]
internal class TestClass : TestBase
{
    private const string OAuthUser = "oauth.user";
    private const string BasicUser = "basicauth.user";

    private string _accessToken;
    private Input _input;
    private Connection _connection;
    private Options _options;

    [OneTimeSetUp]
    public async Task OnetimeSetup()
    {
        _accessToken = await Helpers.GetAccessToken(BaseUrl, ClientId, ClientSecret, OAuthUser, OAuthPass);
    }

    [SetUp]
    public void Setup()
    {
        _input = new Input
        {
            Url = BaseUrl + "/api/now/table/incident",
            Headers = new Header[]
            {
                new Header { Name = "Content-Type", Value = "application/json" },
            },
        };

        _connection = new Connection
        {
            Authentication = Authentication.OAuth,
            Token = _accessToken,
        };

        _options = new Options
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
    public async Task ServiceNow_TestOauth()
    {
        var result = await ServiceNow.GetRecord(_input, _connection, _options, default);
        ClassicAssert.AreEqual(200, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body);
    }

    [Test]
    public async Task ServiceNow_TestBasic()
    {
        _connection.Authentication = Authentication.Basic;
        _connection.Token = null;
        _connection.Username = BasicUser;
        _connection.Password = BasicPass;
        var result = await ServiceNow.GetRecord(_input, _connection, _options, default);
        ClassicAssert.AreEqual(200, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body);
    }
}
