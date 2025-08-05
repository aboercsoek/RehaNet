//--------------------------------------------------------------------------
// File:    TransactionDiagnostics.cs
// Content:	Implementation of record TransactionDiagnostics
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Diagnostic information about a transaction.
/// </summary>
/// <param name="TransactionId">The transaction identifier</param>
/// <param name="IsolationLevel">The isolation level of the transaction</param>
/// <param name="State">The current state of the transaction</param>
/// <param name="StartTime">When the transaction was started</param>
/// <param name="Duration">The duration of the transaction</param>
public sealed record TransactionDiagnostics(
    Guid TransactionId,
    IsolationLevel IsolationLevel,
    TransactionState State,
    DateTime StartTime,
    TimeSpan Duration)
{
    /// <summary>
    /// Gets whether the transaction is currently active
    /// </summary>
    public bool IsActive => State == TransactionState.Active;

    /// <summary>
    /// Gets whether the transaction has completed (committed or rolled back)
    /// </summary>
    public bool IsCompleted => State == TransactionState.Committed || State == TransactionState.RolledBack;

    /// <summary>
    /// Gets whether the transaction is long-running (more than 30 seconds)
    /// </summary>
    public bool IsLongRunning => Duration.TotalSeconds > 30;

    /// <summary>
    /// Gets a human-readable description of the transaction
    /// </summary>
    public string Description => $"Transaction {TransactionId:N}[{State}] - {IsolationLevel} - {Duration.TotalSeconds:F2}s";

    /// <summary>
    /// Creates a transaction diagnostics record for an active transaction
    /// </summary>
    public static TransactionDiagnostics CreateActive(Guid transactionId, IsolationLevel isolationLevel, DateTime startTime)
        => new(transactionId, isolationLevel, TransactionState.Active, startTime, DateTime.UtcNow - startTime);
}
