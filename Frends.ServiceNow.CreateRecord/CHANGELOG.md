# Changelog

## [2.0.0] - 2026-12-07
### Changed
- **[Breaking Change]** Moved `Input.Url`, `Options.Authentication`, `Options.Username`, `Options.Password` and `Options.Token` to the new `Connection` tab.
- Added an Error object to returned unsuccessful HTTP responses when `ThrowExceptionOnErrorResponse` is false.
- **[Breaking Change]** When `ThrowExceptionOnErrorResponse` is true, unsuccessful HTTP responses are handled according to `ThrowErrorOnFailure`: thrown when true, returned as a failed Result when false.
- Added support for .NET 8 and .NET 10 and dropped support for all other target frameworks (including .NET 6).
- Added `Success` and `Error` to the `Result` tab
- Added `ThrowErrorOnFailure` and `ErrorMessageOnFailure` to `Options` tab to optionally return failures instead of throwing and to customize failure messages.

## [1.1.0] - 2025-03-18
### Changed
- Update packages:
  Newtonsoft.Json                    12.0.3 -> 13.0.3
  System.ComponentModel.Annotations  4.7.0  -> 5.0.0
  System.Runtime.Caching             7.0.0  -> 9.0.3
  coverlet.collector                 3.1.2  -> 6.0.4
  Microsoft.NET.Test.Sdk             16.6.1 -> 17.13.0
  nunit                              3.12.0 -> 4.3.2
  NUnit3TestAdapter                  3.17.0 -> 5.0.0

## [1.0.0] - 2023-10-16
### Changed
- Initial implementation
