// <copyright file="LedgerContextFactory.cs" company="Tangent Atlas">
//    Copyright © Tangent Atlas. All rights reserved.
// </copyright>
// <author>Donald Airey</author>
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AtlasLedger.Model.Master;

/// <summary>
/// The factory for creating the Entity Framework tooling for making instances of the database.
/// </summary>
public class LedgerContextFactory : IDesignTimeDbContextFactory<LedgerContext>
{
    /// <inheritdoc/>
    public LedgerContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("AtlasLedger_DesignTimeConnectionString")
            ?? "Server=tcp:localhost;Database=design-time-only;Encrypt=True;TrustServerCertificate=True;";
        var optionsBuilder = new DbContextOptionsBuilder<LedgerContext>();
        optionsBuilder.UseSqlServer(connectionString);
        return new LedgerContext(optionsBuilder.Options);
    }
}
