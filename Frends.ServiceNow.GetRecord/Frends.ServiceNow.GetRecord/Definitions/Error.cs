namespace Frends.ServiceNow.GetRecord.Definitions;

using System;

/// <summary>
/// Error that occurred while retrieving a ServiceNow record.
/// </summary>
public class Error
{
    /// <summary>
    /// Gets or sets the description of the failure.
    /// </summary>
    /// <example>Request to ServiceNow failed with status code 404.</example>
    public string Message { get; set; }

    /// <summary>
    /// Gets or sets the original exception describing the failure.
    /// </summary>
    /// <example>object { Exception AdditionalInfo }</example>
    public Exception AdditionalInfo { get; set; }
}
