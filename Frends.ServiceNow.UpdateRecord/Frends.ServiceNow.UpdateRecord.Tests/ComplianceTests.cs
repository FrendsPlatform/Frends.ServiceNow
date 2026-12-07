namespace Frends.ServiceNow.UpdateRecord.Tests;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Frends.ServiceNow.UpdateRecord.Definitions;
using NUnit.Framework;

[TestFixture]
internal class ComplianceTests
{
    [Test]
    public async Task UpdateRecord_ReturnsFailureWhenConfiguredNotToThrow()
    {
        var options = new Options
        {
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = "Unable to update the ServiceNow record",
        };

        var result = await ServiceNow.UpdateRecord(new Input { Url = string.Empty }, new Connection(), options, CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.Message, Does.StartWith("Unable to update the ServiceNow record:"));
        Assert.That(result.Error.AdditionalInfo, Is.TypeOf<ArgumentNullException>());
    }

    [Test]
    public void UpdateRecord_StillThrowsByDefault()
    {
        Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await ServiceNow.UpdateRecord(new Input { Url = string.Empty }, new Connection(), new Options(), CancellationToken.None));
    }

    [Test]
    public void Result_PreservesExistingResponseFieldsOnSuccess()
    {
        var body = new { id = "record123" };
        var headers = new Dictionary<string, string> { ["content-type"] = "application/json" };

        var result = new Result(body, headers, 200);

        Assert.Multiple(() =>
        {
            Assert.That(result.Success, Is.True);
            Assert.That(result.Error, Is.Null);
            Assert.That(result.Body, Is.SameAs(body));
            Assert.That(result.Headers, Is.SameAs(headers));
            Assert.That(result.StatusCode, Is.EqualTo(200));
        });
    }
}
