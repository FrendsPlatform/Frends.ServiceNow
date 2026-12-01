# Changelog

## [1.2.0] - 2026-12-01
### Changed
- Target frameworks are now .NET 8 and .NET 10 only; .NET 6 support was dropped.
- Replaced workflows with the current FrendsTasks template workflows.
- Tests now load secrets from a git-ignored `.env` file using dotenv.net.
- Added success and error details to the delete result, with options to return failures or customize thrown error messages.

## [1.1.0] - 2025-03-18
### Changed
- Updated packages:
  Newtonsoft.Json                    12.0.3 -> 13.0.3
  System.ComponentModel.Annotations  4.7.0  -> 5.0.0
  System.Runtime.Caching             7.0.0  -> 9.0.3
  coverlet.collector                 3.1.2  -> 6.0.4
  Microsoft.NET.Test.Sdk             16.6.1 -> 17.13.0
  nunit                              3.12.0 -> 4.3.2
  NUnit3TestAdapter                  3.17.0 -> 5.0.0

## [1.0.0] - 2023-10-18
### Added
- Initial implementation
