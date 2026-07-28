// <copyright file="TenantMembership.cs" company="Tangent Atlas">
//    Copyright © AtlasLedger. All rights reserved.
// </copyright>
// <author>Donald Airey</author>
using System.Collections.Concurrent;
using AtlasLedger.Model.Master;

namespace AtlasLedger.Model;

/// <summary>
/// Maintains the user-to-tenant mapping as an in-memory projection kept current by the model's
/// change feed. The mapping is built once at construction and updated forward as membership rows
/// change, so authorization never locks or walks the data model on the request path.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="TenantMembership"/> class.
/// </remarks>
/// <param name="ledger">The authoritative in-memory model.</param>
public sealed class TenantMembership(Ledger ledger) : ITenantMembership, IDisposable
{
    /// <summary>
    /// The <c>UserType</c> value that designates an all-tenant operator. Confirm this matches the
    /// value the model actually uses, or source operator status differently (for example, a role).
    /// </summary>
    private const string OperatorUserType = "Operator";

    /// <summary>
    /// A shared empty set returned for unknown users so callers fail closed.
    /// </summary>
    private static readonly IReadOnlySet<Guid> Empty = new HashSet<Guid>();

    /// <summary>
    /// Maps a user identifier to the immutable set of tenants that user may access. The value is
    /// replaced wholesale on every change (never mutated in place) so readers always observe a
    /// consistent snapshot.
    /// </summary>
    private readonly ConcurrentDictionary<Guid, IReadOnlySet<Guid>> tenantsByUser = new();

    /// <summary>
    /// The set of users that are all-tenant operators. Used as a concurrent set.
    /// </summary>
    private readonly ConcurrentDictionary<Guid, byte> operators = new();

    /// <summary>
    /// The authoritative in-memory model.
    /// </summary>
    private readonly Ledger ledger = ledger;

    /// <inheritdoc/>
    public bool TryGetTenants(Guid userId, out IReadOnlySet<Guid> tenants)
    {
        if (this.tenantsByUser.TryGetValue(userId, out var set))
        {
            tenants = set;
            return true;
        }

        tenants = Empty;
        return false;
    }

    /// <inheritdoc/>
    public bool IsOperator(Guid userId) => this.operators.ContainsKey(userId);

    /// <inheritdoc/>
    public void Dispose()
    {
        this.ledger.Users.RowChanged -= this.OnUserChanged;
    }

    /// <summary>
    /// Applies a user change to the operator set.
    /// </summary>
    private void OnUserChanged(object? sender, RowChangedEventArgs<AtlasLedger.Model.DataTransferObjects.User> e)
    {
        AtlasLedger.Model.DataTransferObjects.User row = e.Row;
        if (row.DataAction == DataAction.Remove)
        {
            this.operators.TryRemove(row.UserId, out _);
        }
        else
        {
            this.ApplyOperator(row.UserId, row.UserType);
        }
    }

    /// <summary>
    /// Adds or removes a user from the operator set based on the user's type.
    /// </summary>
    private void ApplyOperator(Guid userId, string userType)
    {
        if (string.Equals(userType, OperatorUserType, StringComparison.Ordinal))
        {
            this.operators.TryAdd(userId, 0);
        }
        else
        {
            this.operators.TryRemove(userId, out _);
        }
    }

    /// <summary>
    /// Publishes a new tenant set for the user that includes <paramref name="tenantId"/>. A brand-new
    /// set is published rather than mutating the existing one, so any reader holding the prior set
    /// keeps a consistent, immutable snapshot.
    /// </summary>
    private void AddMembership(Guid userId, Guid tenantId)
    {
        this.tenantsByUser.AddOrUpdate(
            userId,
            _ => new HashSet<Guid> { tenantId },
            (_, existing) => new HashSet<Guid>(existing) { tenantId });
    }

    /// <summary>
    /// Publishes a new tenant set for the user with <paramref name="tenantId"/> removed.
    /// </summary>
    private void RemoveMembership(Guid userId, Guid tenantId)
    {
        this.tenantsByUser.AddOrUpdate(
            userId,
            _ => new HashSet<Guid>(),
            (_, existing) =>
            {
                var updated = new HashSet<Guid>(existing);
                updated.Remove(tenantId);
                return updated;
            });
    }
}
