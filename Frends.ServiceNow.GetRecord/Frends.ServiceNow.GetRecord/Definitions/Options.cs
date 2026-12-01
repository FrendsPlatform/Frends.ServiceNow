namespace Frends.ServiceNow.GetRecord.Definitions;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Options class
/// </summary>
public class Options
{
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

    /// <summary>
    /// Gets or sets the timeout in seconds to be used for the connection and operation.
    /// </summary>
    /// <example>30</example>
    [DefaultValue(30)]
    public int ConnectionTimeoutSeconds { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether redirects are followed.
    /// </summary>
    /// <example>true</example>
    [DefaultValue(true)]
    public bool FollowRedirects { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether certificate errors are ignored.
    /// </summary>
    /// <example>true</example>
    public bool AllowInvalidCertificate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether faulty response content-type charset headers are allowed.
    /// </summary>
    /// <example>true</example>
    public bool AllowInvalidResponseContentTypeCharSet { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether an unsuccessful HTTP response throws an exception.
    /// </summary>
    /// <example>true</example>
    public bool ThrowExceptionOnErrorResponse { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether cookies are handled automatically. Defaults to true.
    /// </summary>
    /// <example>true</example>
    [DefaultValue(true)]
    public bool AutomaticCookieHandling { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to throw an exception when the task fails.
    /// </summary>
    /// <example>true</example>
    [DefaultValue(true)]
    public bool ThrowErrorOnFailure { get; set; } = true;

    /// <summary>
    /// Gets or sets the message to prepend to the error when the task fails.
    /// </summary>
    /// <example>Failed to retrieve ServiceNow record</example>
    [DisplayFormat(DataFormatString = "Text")]
    [DefaultValue("")]
    public string ErrorMessageOnFailure { get; set; } = string.Empty;
}
