namespace Frends.ServiceNow.FetchAccessToken.Definitions;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Input class usually contains parameters that are required.
/// </summary>
public class Input
{
    /// <summary>
    /// The base URL to the ServiceNow instance.
    /// </summary>
    /// <example>https://dev123456.service-now.com</example>
    [DisplayFormat(DataFormatString = "Text")]
    public string Url { get; set; }
}
