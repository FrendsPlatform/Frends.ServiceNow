# Frends.ServiceNow.GetRecord
Frends Task for retrieving records from ServiceNow.

[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](https://opensource.org/licenses/MIT)
[![Build](https://github.com/FrendsPlatform/Frends.ServiceNow/actions/workflows/GetRecord_main_release.yml/badge.svg)](https://github.com/FrendsPlatform/Frends.ServiceNow/actions)
![Coverage](https://app-github-custom-badges.azurewebsites.net/Badge?key=FrendsPlatform/Frends.ServiceNow/Frends.ServiceNow.GetRecord|main)

## Installing

You can install the Task via frends UI Task View.

## Building

### Clone a copy of the repository

`git clone https://github.com/FrendsPlatform/Frends.ServiceNow.git`

### Build the project

`dotnet build`

### Run tests

The tests run against a live ServiceNow instance. A free Personal Developer Instance (PDI) from https://developer.servicenow.com is sufficient. A PDI hibernates when idle, so wake it up before running the tests.

#### Setting up ServiceNow for tests

1. Request a PDI. To do that just signup at https://developer.servicenow.com and create new instance. You get an instance URL (`https://devXXXXXX.service-now.com`) and an `admin` account.
2. Create two users in **User Administration > Users**:
   - `oauth.user`
   - `basicauth.user`
3. Add each user a role that allows creating incidents (e.g. `itil`, `rest_api_explorer`).
4. Set **Identity type** to **Machine** for both. Otherwise ServiceNow denies basic-auth API calls for interactive-login users.
5. Set a password for each user (use **Set Password** on the user record) and make sure **Password needs reset** is unchecked.
6. Create an OAuth client in **System OAuth > Application Registry > New > [Deprecated UI] Create an OAuth API endpoint for external clients**:
   - Name: e.g. `frends-tests`
   - Auth Scope: `useraccount` (without it the Table API returns `Access to unscoped api is not allowed`)
   - Save, then copy the generated **Client ID** and **Client Secret**.

### Create a NuGet package

`dotnet pack --configuration Release`

### Third-party licenses

SonarAnalyzer.CSharp version (unmodified version 9.8.0.76515) used to analyze bugs, vulnerabilities and code smells uses LGPLv3, full text and source code can be found in https://github.com/SonarSource/sonar-dotnet.