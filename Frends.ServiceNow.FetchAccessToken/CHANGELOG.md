# Changelog

## [2.0.0] - 2026-12-07
### Changed
- **[Breaking Change]** Added new `Connection` tab. Moved `GrantType` (authentication), `ClientId`, `ClientSecret`, `Username`, `Password`, `RefreshToken` (token) and `Properties` from `Input` to `Connection`.
- Added support for .NET 8 and .NET 10 and dropped support for all other target frameworks (including .NET 6).
- Added `Success` and `Error` to the `Result` tab
- Added `ThrowErrorOnFailure` and `ErrorMessageOnFailure` to `Options` tab to optionally return failures instead of throwing and to customize failure messages.

## [1.0.0] - 2023-10-17
### Changed
- Initial implementation
