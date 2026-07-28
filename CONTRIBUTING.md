# Contributing to AtlasLedger

Thank you for your interest in contributing! This document outlines the conventions
and workflow for contributors.

## Code Style

This project follows Microsoft's ASP.NET Core open-source conventions:

- **Namespaces:** File-scoped (`namespace Foo.Bar;`)
- **Indentation:** 4 spaces
- **Nullable:** Enabled — all nullable warnings must be resolved
- **`var`:** Preferred where the type is apparent
- **XML docs:** Required on all public types and members

Style is enforced via `.editorconfig` at the solution root and StyleCop
(`stylecop.json`).

## Branch Naming

| Type | Pattern | Example |
|------|---------|---------|
| Feature | `feature/short-description` | `feature/orders-endpoint` |
| Bug fix | `fix/short-description` | `fix/auth-token-expiry` |
| Docs | `docs/short-description` | `docs/contributing-guide` |

## Pull Request Process

1. Fork the repository and create your branch from `main`
2. Add XML doc comments on any public API surface you touch
3. Ensure `dotnet build` passes with no errors
4. Open a pull request with a clear description of the change

## Adding a New Resource (e.g. `Orders`)

The model, its data-transfer objects, and its REST controller are generated
together from the schema - don't hand-write a parallel set of Models/
Services/Controllers files for a new resource type.

1. Add the new entity/table to `AtlasLedger.Model/Ledger.xsd`
2. In Visual Studio, right-click `Ledger.xsd` -> "Run Custom Tool" to
   regenerate `Ledger.Designer.cs` (do not hand-edit that file directly -
   changes will be overwritten on the next regeneration)
3. Review the generated controller, `DbSet<T>` addition, and any
   `RowChanged` wiring the generator produced
4. If the new resource needs tenant-scoped access rules beyond the default
   pattern in `AccountsController`, follow that file's shape (it's the
   reference example for tenant isolation, not code-generated itself)

## Reporting Issues

Please include: `AtlasLedger.Model` package version, .NET version (`dotnet --version`),
steps to reproduce, and expected vs actual behaviour.
