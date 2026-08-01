// <copyright file="ClaimsPrincipleExtensions.cs" company="Tangent Atlas">
//    Copyright © Tangent Atlas. All rights reserved.
// </copyright>
// <author>Donald Airey</author>
using System.Security.Claims;

namespace AtlasLedger.Model;

/// <summary>
/// A user.
/// </summary>
public static class ClaimsPrincipleExtensions
{
    /// <summary>
    /// Gets the user id.
    /// </summary>
    /// <param name="claimsPrinciple">The claims principle.</param>
    /// <returns>The current user's identification.</returns>
    public static Guid GetUserId(this ClaimsPrincipal claimsPrinciple)
    {
        return Guid.Empty;
    }
}
