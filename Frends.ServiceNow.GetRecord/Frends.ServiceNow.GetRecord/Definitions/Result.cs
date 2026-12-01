namespace Frends.ServiceNow.GetRecord.Definitions;

using System.Collections.Generic;

/// <summary>
/// Result class
/// </summary>
public class Result
{
    internal Result(object body, Dictionary<string, string> headers, int statusCode, Error error = null)
    {
        Body = body;
        Headers = headers;
        StatusCode = statusCode;
        Success = error == null;
        Error = error;
    }

    /// <summary>
    /// Gets a value indicating whether the task completed successfully.
    /// </summary>
    /// <example>true</example>
    public bool Success { get; private set; }

    /// <summary>
    /// Gets the error that occurred during task execution, or null on success.
    /// </summary>
    /// <example>null</example>
    public Error Error { get; private set; }

    /// <summary>
    /// Gets the body of the response.
    /// </summary>
    /// <example>{"id": "abcdefghijkl123456789",  "success": true,  "errors": []}</example>
    public dynamic Body { get; private set; }

    /// <summary>
    /// Gets the headers of the response.
    /// </summary>
    /// <example>{[ "content-type": "application/json", ... ]}</example>
    public Dictionary<string, string> Headers { get; private set; }

    /// <summary>
    /// Gets the status code of the response.
    /// </summary>
    /// <example>200</example>
    public int StatusCode { get; private set; }
}
