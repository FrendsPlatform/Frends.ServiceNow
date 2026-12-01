# Changelog

## [1.2.0] - 2026-12-01
### Changed
- Added support for .NET 8 and .NET 10 and dropped support for all other target frameworks (including .NET 6).
- Replaced workflow files with the new template-based ones.
- Tests now load secrets from a `.env` file using dotenv.net.
- Added success and error details to the result, with options to return failures instead of throwing and to customize failure messages.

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
