namespace Frends.ServiceNow.FetchAccessToken.Definitions;

/// <summary>
/// Custom property class for customly made url encoded message.
/// </summary>
public class CustomProperty
{
    /// <summary>
    /// Name of the custom property.
    /// </summary>
    /// <example>grant_type</example>
    public string Name { get; set; }

    /// <summary>
    /// Value of the custom property.
    /// </summary>
    /// <example>password</example>
    public string Value { get; set; }
}
