using System;

namespace Frends.ServiceNow.CreateRecord.Definitions;

/// <summary>
/// Error that occurred while creating a ServiceNow record.
/// </summary>
public class Error
{
    /// <summary>
    /// Summary of the error.
    /// </summary>
    /// <example>Unable to create the ServiceNow record: request timed out</example>
    public string Message { get; set; }

    /// <summary>
    /// Additional information about the error.
    /// </summary>
    /// <example>object { Exception AdditionalInfo }</example>
    public Exception AdditionalInfo { get; set; }
}
