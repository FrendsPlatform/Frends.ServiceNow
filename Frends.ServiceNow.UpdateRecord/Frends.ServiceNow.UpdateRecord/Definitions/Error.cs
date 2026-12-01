namespace Frends.ServiceNow.UpdateRecord.Definitions;

using System;

/// <summary>
/// Details of a failed update.
/// </summary>
public class Error
{
    /// <summary>
    /// Description of the failure.
    /// </summary>
    /// <example>Unable to update the ServiceNow record: Request timed out</example>
    public string Message { get; set; }

    /// <summary>
    /// Original exception, if one was thrown.
    /// </summary>
    /// <example>object { Exception AdditionalInfo }</example>
    public Exception AdditionalInfo { get; set; }
}
