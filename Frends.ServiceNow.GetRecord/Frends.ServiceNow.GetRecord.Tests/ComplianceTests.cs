namespace Frends.ServiceNow.GetRecord.Tests;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Frends.ServiceNow.GetRecord.Definitions;
using NUnit.Framework;

/// <summary>
/// Tests for task results and configurable failure handling without a ServiceNow connection.
/// </summary>
[TestFixture]
public class ComplianceTests
{
    [Test]
    public void SuccessfulResultHasNoError()
    {
        var result = new Result("record", new Dictionary<string, string>(), 200);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Error, Is.Null);
        Assert.That(result.StatusCode, Is.EqualTo(200));
    }

    [Test]
    public async Task FailureCanBeReturnedWithCustomMessage()
    {
        var result = await ServiceNow.GetRecord(
            new Input { Headers = Array.Empty<Header>() },
            new Connection { Url = string.Empty },
            new Options { ThrowErrorOnFailure = false, ErrorMessageOnFailure = "Failed to retrieve ServiceNow record" },
            CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.Message, Does.StartWith("Failed to retrieve ServiceNow record:"));
        Assert.That(result.Error.AdditionalInfo, Is.TypeOf<ArgumentNullException>());
    }

    [Test]
    public void FailureThrowsByDefault()
    {
        Assert.ThrowsAsync<ArgumentNullException>(async () => await ServiceNow.GetRecord(
            new Input { Headers = Array.Empty<Header>() },
            new Connection { Url = string.Empty },
            new Options(),
            CancellationToken.None));
    }

    [Test]
    public void CancellationAlwaysPropagates()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Assert.ThrowsAsync<OperationCanceledException>(async () => await ServiceNow.GetRecord(
            new Input { Headers = Array.Empty<Header>() },
            new Connection { Url = "https://example.com" },
            new Options { ThrowErrorOnFailure = false, ConnectionTimeoutSeconds = 30 },
            cancellation.Token));
    }
}
