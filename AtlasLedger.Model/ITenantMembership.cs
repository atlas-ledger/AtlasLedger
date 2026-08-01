// <copyright file="ITenantMembership.cs" company="Tangent Atlas">
//    Copyright © Tangent Atlas. All rights reserved.
// </copyright>
// <author>Donald Airey</author>
namespace AtlasLedger.Model;

/// <summary>
/// The tenant membership interface.
/// </summary>
public interface ITenantMembership
{
    /// <summary>
    /// Gets the set of tenants the given user may access.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="tenants">
    /// When this method returns, the immutable set of tenants the user may access; an empty set
    /// when the user is unknown.
    /// </param>
    /// <returns><see langword="true"/> if the user is known; otherwise, <see langword="false"/>.</returns>
    bool TryGetTenants(Guid userId, out IReadOnlySet<Guid> tenants);

    /// <summary>
    /// Gets a value indicating whether the given user is an operator with access to every tenant.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <returns><see langword="true"/> if the user is an operator; otherwise, <see langword="false"/>.</returns>
    bool IsOperator(Guid userId);
}
