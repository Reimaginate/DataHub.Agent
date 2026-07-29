# DataHub Agent

This repository contains the buildable public source snapshot for version
1.4.0-rc4 of the core Reimaginate DataHub agent packages:

- `Reimaginate.DataHub.Agent`
- `Reimaginate.DataHub.Agent.TestFramework`

Release tags identify the source corresponding to published NuGet packages.

## Build

Install the .NET 10 SDK, then run:

```powershell
dotnet restore .\Reimaginate.DataHub.Agent.slnx
dotnet build .\Reimaginate.DataHub.Agent.slnx --configuration Release
```

## Vendor-maintained source

This project is maintained and released by Reimaginate. Its source code is
provided under the MIT License to support transparency, debugging,
customisation, and customer assurance.

The MIT License permits customers to inspect, modify, and redistribute this
software. Reimaginate supports only official, unmodified builds and releases
unless otherwise agreed under a commercial support arrangement.

External pull requests are not accepted. Reproducible bug reports and feature
requests are welcome through the structured GitHub issue forms, but GitHub
Issues are not a support channel and do not carry a response or implementation
commitment. Report security vulnerabilities privately as described in
[SECURITY.md](SECURITY.md).

Customers may send reproduction details or proposed patches through
[support@reimaginate.online](mailto:support@reimaginate.online). Reimaginate
decides whether to independently incorporate suggested changes.

See [SUPPORT.md](SUPPORT.md) for the support policy.

## License

The Agent source and official Agent packages are licensed under the
[MIT License](LICENSE), including Agent copies of code that may also appear in
DataHub. DataHub client and shared-contract dependencies remain separately
licensed under DataHub's Business Source License 1.1. See
[LICENSING.md](LICENSING.md) and
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
