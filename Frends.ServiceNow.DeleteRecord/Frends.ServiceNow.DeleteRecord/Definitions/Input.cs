namespace Frends.ServiceNow.DeleteRecord.Definitions;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Input class
/// </summary>
public class Input
{
    /// <summary>
    /// List of HTTP headers to be added to the request.
    /// </summary>
    /// <example>Name: Content-Type, Value: application/json</example>
    public Header[] Headers { get; set; }
}
