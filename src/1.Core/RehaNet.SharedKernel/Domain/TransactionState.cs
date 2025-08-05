//--------------------------------------------------------------------------
// File:    TransactionState.cs
// Content:	Definition of enumeration TransactionState
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Enumeration of possible transaction states.
/// </summary>
public enum TransactionState
{
    /// <summary>
    /// The transaction is active and can accept operations.
    /// </summary>
    Active,

    /// <summary>
    /// The transaction has been committed successfully.
    /// </summary>
    Committed,

    /// <summary>
    /// The transaction has been rolled back.
    /// </summary>
    RolledBack,

    /// <summary>
    /// The transaction is in an unknown or error state.
    /// </summary>
    Unknown
}