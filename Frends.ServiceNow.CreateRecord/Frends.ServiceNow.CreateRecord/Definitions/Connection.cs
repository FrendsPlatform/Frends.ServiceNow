namespace Frends.ServiceNow.CreateRecord.Definitions;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Connection settings for the ServiceNow instance.
/// </summary>
public class Connection
{
    /// <summary>
    /// The URL with protocol and path to the ServiceNow instance. You can include query parameters directly in the URL.
    /// </summary>
    /// <example>https://dev123456.service-now.com/api/now/table/incident</example>
    [DefaultValue("https://dev123456.service-now.com/api/now/table/{tableName}")]
    [DisplayFormat(DataFormatString = "Text")]
    public string Url { get; set; }

    /// <summary>
    /// Method of authenticating the request. ServiceNow REST APIs support basic authentication and OAuth.
    /// </summary>
    /// <example>OAuth</example>
    public Authentication Authentication { get; set; }

    /// <summary>
    /// Username for basic authentication.
    /// </summary>
    /// <example>integration.user</example>
    [UIHint(nameof(Authentication), "", Authentication.Basic)]
    public string Username { get; set; }

    /// <summary>
    /// Password for the user.
    /// </summary>
    /// <example>Password123</example>
    [PasswordPropertyText]
    [UIHint(nameof(Authentication), "", Authentication.Basic)]
    public string Password { get; set; }

    /// <summary>
    /// OAuth access token used in the Authorization header.
    /// </summary>
    /// <example>sample-access-token</example>
    [PasswordPropertyText]
    [UIHint(nameof(Authentication), "", Authentication.OAuth)]
    public string Token { get; set; }
}
