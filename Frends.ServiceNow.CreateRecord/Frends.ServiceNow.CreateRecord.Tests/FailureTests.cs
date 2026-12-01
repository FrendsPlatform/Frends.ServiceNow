namespace Frends.ServiceNow.CreateRecord.Tests;

using System;
using System.Threading;
using System.Threading.Tasks;
using Frends.ServiceNow.CreateRecord.Definitions;
using NUnit.Framework;

[TestFixture]
internal class FailureTests
{
    [Test]
    public async Task CreateRecord_ReturnsFailure_WhenThrowingIsDisabled()
    {
        var input = new Input { Url = "not-a-valid-uri", Headers = Array.Empty<Header>() };
        var options = new Options
        {
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = "Unable to create the ServiceNow record",
            ConnectionTimeoutSeconds = 30,
        };

        var result = await ServiceNow.CreateRecord(input, options, CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.Message, Does.StartWith("Unable to create the ServiceNow record:"));
        Assert.That(result.Error.AdditionalInfo, Is.TypeOf<UriFormatException>());
    }

    [Test]
    public void CreateRecord_ThrowsOriginalException_ByDefault()
    {
        var input = new Input { Url = "not-a-valid-uri", Headers = Array.Empty<Header>() };

        Assert.ThrowsAsync<UriFormatException>(async () =>
            await ServiceNow.CreateRecord(input, new Options { ConnectionTimeoutSeconds = 30 }, CancellationToken.None));
    }

    [Test]
    public void CreateRecord_ThrowsCustomMessage_WhenConfigured()
    {
        var input = new Input { Url = "not-a-valid-uri", Headers = Array.Empty<Header>() };
        var options = new Options
        {
            ErrorMessageOnFailure = "Unable to create the ServiceNow record",
            ConnectionTimeoutSeconds = 30,
        };

        var exception = Assert.ThrowsAsync<Exception>(async () =>
            await ServiceNow.CreateRecord(input, options, CancellationToken.None));

        Assert.That(exception.Message, Is.EqualTo("Unable to create the ServiceNow record"));
        Assert.That(exception.InnerException, Is.TypeOf<UriFormatException>());
    }

    [Test]
    public void CreateRecord_PreservesEmptyUrlValidation()
    {
        var input = new Input { Url = string.Empty };

        Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await ServiceNow.CreateRecord(input, new Options { ThrowErrorOnFailure = false }, CancellationToken.None));
    }

    [Test]
    public void CreateRecord_DoesNotSwallowCancellation()
    {
        var input = new Input
        {
            Url = "https://example.service-now.com/api/now/table/incident",
            Headers = Array.Empty<Header>(),
        };
        var options = new Options { ThrowErrorOnFailure = false, ConnectionTimeoutSeconds = 30 };
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Assert.ThrowsAsync<OperationCanceledException>(async () =>
            await ServiceNow.CreateRecord(input, options, cancellation.Token));
    }
}
