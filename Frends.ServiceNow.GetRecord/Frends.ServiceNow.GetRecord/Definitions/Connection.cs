namespace Frends.ServiceNow.GetRecord.Definitions;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Connection class
/// </summary>
public class Connection
{
    /// <summary>
    /// Gets or sets the URL with protocol and path to the ServiceNow instance. You can include query parameters directly in the URL.
    /// </summary>
    /// <example>https://dev123456.service-now.com/api/now/table/{tableName}/{sys_id}</example>
    [DefaultValue("https://dev123456.service-now.com/api/now/table/{tableName}/{sys_id}")]
    [DisplayFormat(DataFormatString = "Text")]
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the method of authenticating the request. By default, ServiceNow REST APIs use basic authentication or OAuth.
    /// </summary>
    /// <example>OAuth</example>
    public Authentication Authentication { get; set; }

    /// <summary>
    /// Gets or sets the username for basic authentication.
    /// </summary>
    /// <example>Username</example>
    [UIHint(nameof(Authentication), "", Authentication.Basic)]
    public string Username { get; set; }

    /// <summary>
    /// Gets or sets the password for the user.
    /// </summary>
    /// <example>Password123</example>
    [PasswordPropertyText]
    [UIHint(nameof(Authentication), "", Authentication.Basic)]
    public string Password { get; set; }

    /// <summary>
    /// Gets or sets the token to be used for the request. Token will be added as an Authorization header.
    /// </summary>
    /// <example>Token123</example>
    [PasswordPropertyText]
    [UIHint(nameof(Authentication), "", Authentication.OAuth)]
    public string Token { get; set; }
}
