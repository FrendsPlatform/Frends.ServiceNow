# Changelog

## [2.0.0] - 2026-12-01
### Changed
- **[Breaking Change]** Added new `Connection` tab and moved `Url` (from `Input`) and `Authentication`, `Username`, `Password` and `Token` (from `Options`) into it.
- Added support for .NET 8 and .NET 10 and dropped support for all other target frameworks (including .NET 6).
- Added `Success` and `Error` to the `Result` tab
- Added `ThrowErrorOnFailure` and `ErrorMessageOnFailure` to `Options` tab to optionally return failures instead of throwing and to customize failure messages.

## [1.1.0] - 2025-03-18
### Changed
- Update packages
  Newtonsoft.Json           12.0.1         -> 13.0.3
  System.DirectoryServices  7.0.0          -> 9.0.3
  System.Runtime.Caching    7.0.0          -> 9.0.3
  coverlet.collector        3.1.2          -> 6.0.4
  Microsoft.NET.Test.Sdk    16.6.1         -> 17.13.0
  nunit                     3.12.0         -> 4.3.2
  NUnit3TestAdapter         3.17.0         -> 5.0.0
  StyleCop.Analyzers        1.2.0-beta.507 -> 1.2.0-beta.556

## [1.0.0] - 2023-09-18
### Changed
- Initial implementation
