namespace Frends.ServiceNow.FetchAccessToken.Tests;

using System;
using System.Threading.Tasks;
using Frends.ServiceNow.FetchAccessToken.Definitions;
using NUnit.Framework;

[TestFixture]
internal class ErrorHandlingTests
{
    [Test]
    public async Task ShouldReturnErrorResultWhenThrowErrorOnFailureIsFalse()
    {
        var options = new Options { ThrowErrorOnFailure = false, ErrorMessageOnFailure = "Fetching token failed" };

        var result = await ServiceNow.FetchAccessToken(InvalidInput(), InvalidConnection(), options, default);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.Message, Does.StartWith("Fetching token failed: "));
    }

    [Test]
    public void ShouldThrowWhenThrowErrorOnFailureIsTrue()
    {
        var options = new Options { ThrowErrorOnFailure = true, ErrorMessageOnFailure = "Fetching token failed" };

        var ex = Assert.ThrowsAsync<Exception>(async () => await ServiceNow.FetchAccessToken(InvalidInput(), InvalidConnection(), options, default));

        Assert.That(ex.Message, Is.EqualTo("Fetching token failed"));
    }

    private static Input InvalidInput() => new Input
    {
        Url = "not-a-valid-url",
    };

    private static Connection InvalidConnection() => new Connection
    {
        GrantType = GrantType.Password,
        ClientId = "id",
        ClientSecret = "secret",
        Username = "user",
        Password = "pass",
    };
}
