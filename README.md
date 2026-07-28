# AtlasLedger

**AtlasLedger** (`AtlasLedger.Model`) is an open-source financial ledger
engine: account/tenant modeling, an in-memory graph data model (accounts,
edges, nodes, symbols, tenants, users) with async row-level locking, backed
by an Entity Framework Core `DbContext`, plus a generated REST API surface
(ASP.NET Core MVC controllers) over that model.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

---

## What lives here, and what doesn't

This repo ships the **engine**, as a NuGet package (`AtlasLedger.Model`) -
the ledger data model, its generated controllers, and the tenant-membership
domain logic (`ITenantMembership`/`TenantMembership`). It is designed to be
consumed either as a library inside your own host, or via its own generated
controllers if you host it directly.

It deliberately does **not** ship:

- A `Program.cs` / hosting setup, or any deployment configuration
- Authentication wiring (which identity provider, which tenant, which
  client ID) - `ITenantContext` is defined here as an interface; a concrete
  implementation that reads a specific auth setup's claims belongs in
  whoever hosts this
- Anything touching real customer data, credentials, or billing

Tangent Atlas's own production deployment - **TangentAtlas.LedgerService**
- is a separate, private repository that references this package, supplies
the auth-specific `ITenantContext` implementation, and adds hosting,
deployment, and business-specific configuration on top. If you're looking
for a way to just run a ledger, this package plus a small host project
(see `TangentAtlas.LedgerService`'s `Program.cs` for a working example
shape) is the pattern.

---

## Data model

The model is generated from `AtlasLedger.Model/Ledger.xsd` via a custom
single-file generator (`DataModelGenerator`) into `Ledger.Designer.cs`. Do
not hand-edit `Ledger.Designer.cs` - extend the model by editing `Ledger.xsd`
and re-running the generator (right-click the `.xsd` in Visual Studio ->
"Run Custom Tool").

## Building

```bash
dotnet restore
dotnet build
dotnet pack --configuration Release
```

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

[MIT](LICENSE)
