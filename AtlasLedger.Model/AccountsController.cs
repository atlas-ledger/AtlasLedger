// <copyright file="AccountsController.cs" company="Tangent Atlas">
//    Copyright © AtlasLedger. All rights reserved.
// </copyright>
// <author>Donald Airey</author>
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AtlasLedger.Model.Master;

/// <summary>
/// Handles operations against the <see cref="Account"/> table.
/// </summary>
public partial class AccountsController(Ledger ledger, LedgerContext ledgerContext, ILogger<AccountsController> logger, ITenantContext tenantContext)
    : ControllerBase
{
    /// <summary>
    /// The data model.
    /// </summary>
    private readonly Ledger ledger = ledger;

    /// <summary>
    /// The database context.
    /// </summary>
    private readonly LedgerContext ledgerContext = ledgerContext;

    /// <summary>
    /// The log device.
    /// </summary>
    private readonly ILogger logger = logger;

    /// <summary>
    /// The caller's tenant scope, resolved once per request from the validated claims.
    /// </summary>
    private readonly ITenantContext tenantContext = tenantContext;

    /// <summary>
    /// Gets a specific <see cref="Account"/> row.
    /// </summary>
    /// <param name="accountId">The AccountId key.</param>
    /// <returns>The row matching the key or NotFound.</returns>
    [HttpGet("{accountId}")]
    public async Task<IActionResult> GetAccount([FromRoute] Guid accountId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        try
        {
            using var asyncTransaction = new AsyncTransaction();
            await this.ledger.Accounts.EnterReadLockAsync().ConfigureAwait(false);
            var existingRow = this.ledger.Accounts.Find(accountId);
            if (existingRow == null)
            {
                return this.NotFound();
            }

            await existingRow.EnterReadLockAsync().ConfigureAwait(false);

            // Tenant isolation. If the account is outside the caller's tenant scope, answer exactly
            // as if it did not exist. NotFound (rather than Forbid) is deliberate: Forbid would
            // confirm that an account with this id exists in some other tenant, which is itself a
            // cross-tenant information leak.
            if (!this.tenantContext.Allows(existingRow.TenantId))
            {
                return this.NotFound();
            }

            return this.Ok(new Account(existingRow));
        }
        catch (OperationCanceledException operationCanceledException)
        {
            this.logger.LogError(operationCanceledException, "{message}", operationCanceledException.Message);
            return this.StatusCode(StatusCodes.Status408RequestTimeout);
        }
        catch (Exception exception)
        {
            this.logger.LogError(exception, "{message}", exception.Message);
            return this.BadRequest($"{exception.GetType()}: {exception.Message}");
        }
    }

    /// <summary>
    /// Gets the collection of <see cref="Account"/> rows visible to the caller.
    /// </summary>
    /// <returns>The accounts within the caller's tenant scope.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAccounts()
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        try
        {
            using var asyncTransaction = new AsyncTransaction();
            await this.ledger.Accounts.EnterReadLockAsync().ConfigureAwait(false);
            var existingRows = new List<Account>();
            foreach (var existingRow in this.ledger.Accounts)
            {
                await existingRow.EnterReadLockAsync().ConfigureAwait(false);

                // Tenant isolation. Include only rows in the caller's tenant scope; an operator's
                // all-tenant capability is folded into Allows, so this same line serves operators
                // (no special case). The test is an O(1) hit against the per-request HashSet.
                if (this.tenantContext.Allows(existingRow.TenantId))
                {
                    existingRows.Add(new Account(existingRow));
                }
            }

            return this.Ok(existingRows);
        }
        catch (OperationCanceledException operationCanceledException)
        {
            this.logger.LogError(operationCanceledException, "{message}", operationCanceledException.Message);
            return this.StatusCode(StatusCodes.Status408RequestTimeout);
        }
        catch (Exception exception)
        {
            this.logger.LogError(exception, "{message}", exception.Message);
            return this.BadRequest($"{exception.GetType()}: {exception.Message}");
        }
    }
}
