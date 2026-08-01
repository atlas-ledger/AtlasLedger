// <copyright file="AccountType.cs" company="Tangent Atlas">
//    Copyright © Tangent Atlas. All rights reserved.
// </copyright>
// <author>Donald Airey</author>
namespace AtlasLedger.Model;

/// <summary>
/// The account type.
/// </summary>
public enum AccountType
{
    /// <summary>
    /// A group account.
    /// </summary>
    GroupAccount,

    /// <summary>
    /// A managed account.
    /// </summary>
    ManagedAccount,

    /// <summary>
    /// A Weighted Account.
    /// </summary>
    WeightedAccount,
}
