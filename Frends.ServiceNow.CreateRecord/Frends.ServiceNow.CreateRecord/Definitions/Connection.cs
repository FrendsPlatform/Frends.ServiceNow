namespace Frends.ServiceNow.CreateRecord.Definitions;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Connection settings for the ServiceNow instance.
/// </summary>
public class Connection
{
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
