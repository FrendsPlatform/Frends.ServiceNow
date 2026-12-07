namespace Frends.ServiceNow.GetRecord.Definitions;

/// <summary>
/// Input class
/// </summary>
public class Input
{
    /// <summary>
    /// Gets or sets the list of HTTP headers to be added to the request.
    /// </summary>
    /// <example>Name: Content-Type, Value: application/json</example>
    public Header[] Headers { get; set; }
}
