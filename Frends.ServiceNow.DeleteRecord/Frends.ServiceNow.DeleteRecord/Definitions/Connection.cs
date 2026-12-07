namespace Frends.ServiceNow.DeleteRecord.Definitions;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Connection parameters.
/// </summary>
public class Connection
{
    /// <summary>
    /// The URL with protocol and path to the ServiceNow instance. You can include query parameters directly in the url.
    /// </summary>
    /// <example>https://dev123456.service-now.com/api/now/table/{tableName}/{sys_id}</example>
    [DefaultValue("https://dev123456.service-now.com/api/now/table/{tableName}/{sys_id}")]
    [DisplayFormat(DataFormatString = "Text")]
    public string Url { get; set; }

    /// <summary>
    /// Method of authenticating request. By default, ServiceNow REST APIs use basic authentication or OAuth.
    /// </summary>
    /// <example>OAuth</example>
    public Authentication Authentication { get; set; }

    /// <summary>
    /// Username for basic authentication.
    /// </summary>
    /// <example>Username</example>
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
    /// Token to be used for request. Token will be added as Authorization header.
    /// </summary>
    /// <example>Token123</example>
    [PasswordPropertyText]
    [UIHint(nameof(Authentication), "", Authentication.OAuth)]
    public string Token { get; set; }
}
