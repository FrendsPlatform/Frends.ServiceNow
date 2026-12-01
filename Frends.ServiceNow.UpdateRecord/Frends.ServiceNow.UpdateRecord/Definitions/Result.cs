namespace Frends.ServiceNow.UpdateRecord.Definitions;

using System.Collections.Generic;

/// <summary>
/// Result class.
/// </summary>
public class Result
{
    internal Result(object body, Dictionary<string, string> headers, int statusCode)
    {
        Body = body;
        Headers = headers;
        StatusCode = statusCode;
        Success = true;
    }

    /// <summary>
    /// Indicates whether the record was updated successfully.
    /// </summary>
    /// <example>true</example>
    public bool Success { get; internal set; }

    /// <summary>
    /// Details of a failed update, or null on success.
    /// </summary>
    /// <example>object { string Message, Exception AdditionalInfo }</example>
    public Error Error { get; internal set; }

    /// <summary>
    /// Body of response.
    /// </summary>
    /// <example>{"id": "abcdefghijkl123456789",  "success": true,  "errors": []}</example>
    public dynamic Body { get; private set; }

    /// <summary>
    /// Headers of response.
    /// </summary>
    /// <example>{[ "content-type": "application/json", ... ]}</example>
    public Dictionary<string, string> Headers { get; private set; }

    /// <summary>
    /// Statuscode of response.
    /// </summary>
    /// <example>200</example>
    public int StatusCode { get; private set; }
}
