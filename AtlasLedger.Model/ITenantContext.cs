// <copyright file="ITenantContext.cs" company="Tangent Atlas">
//    Copyright © Tangent Atlas. All rights reserved.
// </copyright>
// <author>Donald Airey</author>
namespace AtlasLedger.Model;

/// <summary>
/// Provides the set of tenants the current request is authorized to access. Resolved once per
/// request and consumed by the generated controllers to filter rows by tenant.
/// </summary>
public interface ITenantContext
{
    /// <summary>
    /// Gets a value indicating whether the caller may access every tenant (an operator).
    /// </summary>
    bool IsAllTenants { get; }

    /// <summary>
    /// Gets the set of tenants the caller may access. Empty when the caller is an operator (test
    /// <see cref="IsAllTenants"/> instead) or when the caller has no tenant grants.
    /// </summary>
    IReadOnlySet<Guid> AllowedTenants { get; }

    /// <summary>
    /// Determines whether the caller may access the given tenant.
    /// </summary>
    /// <param name="tenantId">The tenant identifier to test.</param>
    /// <returns><see langword="true"/> if the caller may access the tenant; otherwise, <see langword="false"/>.</returns>
    bool Allows(Guid tenantId);
}
