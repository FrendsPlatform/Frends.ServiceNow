namespace Frends.ServiceNow.DeleteRecord.Definitions;

using System.Collections.Generic;

/// <summary>
/// Result class.
/// </summary>
public class Result
{
    internal Result(object body = null, Dictionary<string, string> headers = null, int statusCode = 0)
    {
        Body = body;
        Headers = headers;
        StatusCode = statusCode;
    }

    /// <summary>
    /// Indicates whether the request succeeded.
    /// </summary>
    /// <example>true</example>
    public bool Success { get; set; }

    /// <summary>
    /// Body of response.
    /// </summary>
    /// <example>{"id": "abcdefghijkl123456789", "success": true, "errors": []}</example>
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

    /// <summary>
    /// Error that occurred while deleting the record, or null on success.
    /// </summary>
    /// <example>object { string Message, Exception AdditionalInfo }</example>
    public Error Error { get; set; }
}
