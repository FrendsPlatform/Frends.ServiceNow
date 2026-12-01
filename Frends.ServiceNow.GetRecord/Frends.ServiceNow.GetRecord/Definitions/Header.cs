namespace Frends.ServiceNow.GetRecord.Definitions;

/// <summary>
/// Request header.
/// </summary>
public class Header
{
    /// <summary>
    /// Gets or sets the name of the header.
    /// </summary>
    /// <example>Accept</example>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the value of the header.
    /// </summary>
    /// <example>application/json</example>
    public string Value { get; set; }
}
