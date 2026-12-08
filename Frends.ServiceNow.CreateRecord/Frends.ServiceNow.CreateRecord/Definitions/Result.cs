namespace Frends.ServiceNow.CreateRecord.Definitions;

using System.Collections.Generic;

/// <summary>
/// Result class
/// </summary>
public class Result
{
    /// <summary>
    /// Indicates whether the record was created successfully.
    /// </summary>
    /// <example>true</example>
    public bool Success { get; set; }

    /// <summary>
    /// Body of response
    /// </summary>
    /// <example>{"result":{"sys_id":"abcdefghijkl123456789"}}</example>
    public dynamic Body { get; set; }

    /// <summary>
    /// Headers of response
    /// </summary>
    /// <example>{"content-type": "application/json"}</example>
    public Dictionary<string, string> Headers { get; set; }

    /// <summary>
    /// Statuscode of response
    /// </summary>
    /// <example>201</example>
    public int StatusCode { get; set; }

    /// <summary>
    /// Error that occurred while creating the record, or null on success.
    /// </summary>
    /// <example>object { string Message, Exception AdditionalInfo }</example>
    public Error Error { get; set; }
}
