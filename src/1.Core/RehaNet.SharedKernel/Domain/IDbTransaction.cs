//--------------------------------------------------------------------------
// File:    IDbTransaction.cs
// Content:	Definition of interface IDbTransaction
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Interface for database transactions that extends the standard IDbTransaction
/// with additional functionality specific to the Unit of Work pattern.
/// </summary>
public interface IDbTransaction : IDisposable, IAsyncDisposable
{
    /// <summary>
    /// Gets the unique identifier for this transaction.
    /// Useful for logging and correlation across multiple operations.
    /// </summary>
    Guid TransactionId { get; }

    /// <summary>
    /// Gets the isolation level of this transaction.
    /// </summary>
    IsolationLevel IsolationLevel { get; }

    /// <summary>
    /// Gets the current state of the transaction.
    /// </summary>
    TransactionState State { get; }

    /// <summary>
    /// Gets when the transaction was started.
    /// Useful for monitoring transaction duration and detecting long-running transactions.
    /// </summary>
    DateTime StartTime { get; }

    /// <summary>
    /// Gets the duration of the transaction so far.
    /// </summary>
    TimeSpan Duration { get; }

    /// <summary>
    /// Commits the transaction asynchronously.
    /// All changes made within the transaction will be persisted to the database.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back the transaction asynchronously.
    /// All changes made within the transaction will be discarded.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    Task RollbackAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commits the transaction synchronously.
    /// Use the async version when possible for better scalability.
    /// </summary>
    void Commit();

    /// <summary>
    /// Rolls back the transaction synchronously.
    /// Use the async version when possible for better scalability.
    /// </summary>
    void Rollback();

    /// <summary>
    /// Creates a savepoint within the transaction.
    /// This allows for partial rollback scenarios.
    /// </summary>
    /// <param name="savepointName">The name of the savepoint</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    Task CreateSavepointAsync(string savepointName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back to a previously created savepoint.
    /// </summary>
    /// <param name="savepointName">The name of the savepoint to rollback to</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    Task RollbackToSavepointAsync(string savepointName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Releases a savepoint, making it no longer available for rollback.
    /// </summary>
    /// <param name="savepointName">The name of the savepoint to release</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    Task ReleaseSavepointAsync(string savepointName, CancellationToken cancellationToken = default);
}
