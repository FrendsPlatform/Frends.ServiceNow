namespace Frends.ServiceNow.DeleteRecord.Tests;

using System;
using System.Threading;
using System.Threading.Tasks;
using Frends.ServiceNow.DeleteRecord.Definitions;
using NUnit.Framework;

[TestFixture]
internal class ErrorHandlingTests
{
    [Test]
    public async Task ReturnsFailureWhenConfiguredNotToThrow()
    {
        var input = new Input { Headers = Array.Empty<Header>() };
        var connection = new Connection { Url = "not a URL", Authentication = Authentication.None };
        var options = new Options
        {
            ConnectionTimeoutSeconds = 30,
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = "Unable to delete the ServiceNow record",
        };

        var result = await ServiceNow.DeleteRecord(input, connection, options, CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.Message, Does.StartWith("Unable to delete the ServiceNow record: "));
        Assert.That(result.Error.AdditionalInfo, Is.TypeOf<UriFormatException>());
    }

    [Test]
    public void ThrowsCustomMessageWhenConfiguredToThrow()
    {
        var input = new Input { Headers = Array.Empty<Header>() };
        var connection = new Connection { Url = "not a URL", Authentication = Authentication.None };
        var options = new Options
        {
            ConnectionTimeoutSeconds = 30,
            ErrorMessageOnFailure = "Unable to delete the ServiceNow record",
        };

        var exception = Assert.ThrowsAsync<Exception>(async () =>
            await ServiceNow.DeleteRecord(input, connection, options, CancellationToken.None));

        Assert.That(exception.Message, Is.EqualTo("Unable to delete the ServiceNow record"));
        Assert.That(exception.InnerException, Is.TypeOf<UriFormatException>());
    }

    [Test]
    public void CancellationIsAlwaysPropagated()
    {
        var input = new Input { Headers = Array.Empty<Header>() };
        var connection = new Connection { Url = "https://example.com/record" };
        var options = new Options { ConnectionTimeoutSeconds = 30, ThrowErrorOnFailure = false };
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Assert.ThrowsAsync<OperationCanceledException>(async () =>
            await ServiceNow.DeleteRecord(input, connection, options, cancellation.Token));
    }
}
