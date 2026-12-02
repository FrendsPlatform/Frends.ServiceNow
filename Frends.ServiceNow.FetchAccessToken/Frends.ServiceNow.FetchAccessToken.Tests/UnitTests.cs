namespace Frends.ServiceNow.FetchAccessToken.Tests;

using System;
using System.Threading.Tasks;
using Frends.ServiceNow.FetchAccessToken.Definitions;
using NUnit.Framework;
using NUnit.Framework.Legacy;

[TestFixture]
internal class UnitTests : TestBase
{
    private static Input defaultInput = new Input();
    private static Options defaultOptions = new Options();

    [SetUp]
    public void Setup()
    {
        defaultInput = new Input()
        {
            Url = Url,
            GrantType = GrantType.Password,
            ClientId = ClientId,
            ClientSecret = ClientSecret,
            Username = Username,
            Password = Password,
        };

        defaultOptions = new Options()
        {
            ConnectionTimeoutSeconds = 30,
            AllowInvalidCertificate = true,
            AllowInvalidResponseContentTypeCharSet = true,
            AutomaticCookieHandling = true,
            FollowRedirects = true,
            ThrowExceptionOnErrorResponse = true,
        };
    }

    [Test]
    public async Task ServiceNow_TestPasswordGrantType()
    {
        var result = await ServiceNow.FetchAccessToken(defaultInput, defaultOptions, default);
        ClassicAssert.AreEqual(200, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body.access_token);
    }

    [Test]
    public async Task ServiceNow_TestRefreshTokenGrantType()
    {
        var result = await ServiceNow.FetchAccessToken(defaultInput, defaultOptions, default);
        var refreshToken = result.Body.refresh_token;
        defaultInput.GrantType = GrantType.Refresh_token;
        defaultInput.Username = null;
        defaultInput.Password = null;
        defaultInput.RefreshToken = refreshToken;
        result = await ServiceNow.FetchAccessToken(defaultInput, defaultOptions, default);
        ClassicAssert.AreEqual(200, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body.access_token);
    }

    [Test]
    public async Task ServiceNow_TestCustomGrantType()
    {
        var input = new Input()
        {
            Url = Url,
            GrantType = GrantType.Custom,
            Properties = new CustomProperty[]
            {
                new CustomProperty() { Name = "grant_type", Value = "password" },
                new CustomProperty() { Name = "client_id", Value = ClientId },
                new CustomProperty() { Name = "client_secret", Value = ClientSecret },
                new CustomProperty() { Name = "username", Value = Username },
                new CustomProperty() { Name = "password", Value = Password },
            },
        };

        var result = await ServiceNow.FetchAccessToken(input, defaultOptions, default);
        ClassicAssert.AreEqual(200, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body.access_token);

        input.Properties = new CustomProperty[]
        {
            new CustomProperty() { Name = "grant_type", Value = "refresh_token" },
            new CustomProperty() { Name = "client_id", Value = ClientId },
            new CustomProperty() { Name = "client_secret", Value = ClientSecret },
            new CustomProperty() { Name = "refresh_token", Value = result.Body.refresh_token },
        };

        result = await ServiceNow.FetchAccessToken(input, defaultOptions, default);
        ClassicAssert.AreEqual(200, result.StatusCode);
        ClassicAssert.IsNotNull(result.Body.access_token);
    }
}
