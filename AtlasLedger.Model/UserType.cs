// <copyright file="UserType.cs" company="Tangent Atlas">
//    Copyright © Tangent Atlas. All rights reserved.
// </copyright>
// <author>Donald Airey</author>
namespace AtlasLedger.Model;

/// <summary>
/// The account type.
/// </summary>
public enum UserType
{
    /// <summary>
    /// An administrator.
    /// </summary>
    Administrator,

    /// <summary>
    /// A group of users.
    /// </summary>
    Group,

    /// <summary>
    /// An individual.
    /// </summary>
    Individual,
}
