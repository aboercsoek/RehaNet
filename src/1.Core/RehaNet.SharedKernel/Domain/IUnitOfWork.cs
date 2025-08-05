//--------------------------------------------------------------------------
// File:    IUnitOfWork.cs
// Content:	Definition of interface IUnitOfWork
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

using System.Data;

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Interface for the Unit of Work pattern, which maintains a list of objects affected by a business transaction
/// and coordinates writing out changes and resolving concurrency problems.
/// </summary>
/// <remarks>
/// The Unit of Work pattern serves several important purposes:
/// 
/// 1. **Transaction Management**: Ensures that all changes within a business operation succeed or fail as a unit
/// 2. **Change Tracking**: Keeps track of all entities that have been modified during a business transaction
/// 3. **Concurrency Control**: Handles optimistic and pessimistic locking scenarios
/// 4. **Performance Optimization**: Batches database operations to reduce round trips
/// 5. **Consistency**: Ensures data consistency across multiple repositories and aggregates
/// 6. **Domain Event Coordination**: Manages when and how domain events are dispatched
/// 
/// Key Design Principles:
/// - One Unit of Work per business transaction/use case
/// - Repositories register changes with the Unit of Work
/// - Actual persistence occurs when SaveChanges is called
/// - Supports both explicit and ambient transaction management
/// - Provides hooks for domain event processing
/// - Handles both synchronous and asynchronous operations
/// 
/// Usage Pattern in RehaNet:
/// 1. Application Service begins Unit of Work
/// 2. Domain logic uses repositories (which register changes)
/// 3. Business rules are validated
/// 4. Domain events are raised by entities
/// 5. SaveChanges commits all changes and dispatches events
/// 6. Transaction is committed or rolled back based on success/failure
/// </remarks>
public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    #region Core Operations

    /// <summary>
    /// Saves all changes made in this unit of work to the underlying data store.
    /// This method coordinates the persistence of all tracked entities and ensures
    /// that domain events are properly dispatched.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The number of entities that were saved to the database</returns>
    /// <remarks>
    /// This method performs the following operations in order:
    /// 1. Validates all tracked entities
    /// 2. Applies audit information (created/modified timestamps)
    /// 3. Persists changes to the database
    /// 4. Dispatches domain events raised by entities
    /// 5. Clears domain events from entities
    /// 
    /// If any step fails, the entire operation is rolled back to maintain consistency.
    /// Domain events are dispatched after successful persistence to ensure
    /// that event handlers see the committed state.
    /// </remarks>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Synchronous version of SaveChangesAsync.
    /// Use the async version when possible for better scalability.
    /// </summary>
    /// <returns>The number of entities that were saved to the database</returns>
    int SaveChanges();

    #endregion

    #region Transaction Management

    /// <summary>
    /// Begins a new database transaction with the default isolation level.
    /// This provides explicit control over transaction boundaries.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>A transaction object that can be used to commit or rollback the transaction</returns>
    /// <remarks>
    /// Use explicit transactions when:
    /// - You need to coordinate multiple SaveChanges calls
    /// - You want to control the exact transaction boundaries
    /// - You need a specific isolation level
    /// - You're calling external services that need to participate in the transaction
    /// 
    /// Example usage:
    /// using var transaction = await unitOfWork.BeginTransactionAsync();
    /// try
    /// {
    ///     // Multiple operations...
    ///     await unitOfWork.SaveChangesAsync();
    ///     // More operations...
    ///     await unitOfWork.SaveChangesAsync();
    ///     await transaction.CommitAsync();
    /// }
    /// catch
    /// {
    ///     await transaction.RollbackAsync();
    ///     throw;
    /// }
    /// </remarks>
    Task<IDbTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begins a new database transaction with the specified isolation level.
    /// </summary>
    /// <param name="isolationLevel">The isolation level for the transaction</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>A transaction object that can be used to commit or rollback the transaction</returns>
    Task<IDbTransaction> BeginTransactionAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken = default);

    /// <summary>
    /// Synchronous version of BeginTransactionAsync.
    /// Use the async version when possible for better scalability.
    /// </summary>
    /// <param name="isolationLevel">The isolation level for the transaction</param>
    /// <returns>A transaction object</returns>
    IDbTransaction BeginTransaction(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted);

    /// <summary>
    /// Gets the current active transaction, if any.
    /// This allows repositories and services to participate in an existing transaction.
    /// </summary>
    /// <remarks>
    /// Returns null if no transaction is currently active.
    /// This property can be used to check if operations are running within a transaction context.
    /// </remarks>
    IDbTransaction? CurrentTransaction { get; }

    /// <summary>
    /// Gets whether a transaction is currently active.
    /// </summary>
    bool HasActiveTransaction { get; }

    #endregion

    #region Change Tracking

    /// <summary>
    /// Gets all entities that have been added to the unit of work.
    /// This includes entities from all repositories managed by this unit of work.
    /// </summary>
    /// <remarks>
    /// This property is useful for:
    /// - Debugging and diagnostics
    /// - Custom validation logic that needs to see all changes
    /// - Audit logging of changes
    /// - Business rules that depend on the scope of changes
    /// </remarks>
    IReadOnlyCollection<object> AddedEntities { get; }

    /// <summary>
    /// Gets all entities that have been modified in the unit of work.
    /// </summary>
    IReadOnlyCollection<object> ModifiedEntities { get; }

    /// <summary>
    /// Gets all entities that have been marked for deletion in the unit of work.
    /// </summary>
    IReadOnlyCollection<object> DeletedEntities { get; }

    /// <summary>
    /// Gets the total number of entities being tracked by this unit of work.
    /// </summary>
    int TrackedEntitiesCount { get; }

    /// <summary>
    /// Checks if there are any pending changes in the unit of work.
    /// This can be used to determine if SaveChanges needs to be called.
    /// </summary>
    /// <returns>True if there are unsaved changes, false otherwise</returns>
    bool HasPendingChanges { get; }

    /// <summary>
    /// Discards all changes made to tracked entities and resets them to their original state.
    /// This is useful for implementing "cancel" functionality or handling errors.
    /// </summary>
    /// <remarks>
    /// This method:
    /// - Reverts all modified entities to their original values
    /// - Removes all added entities from tracking
    /// - Cancels all delete operations
    /// - Clears all domain events
    /// 
    /// Use with caution as this cannot be undone.
    /// </remarks>
    void DiscardChanges();

    /// <summary>
    /// Reloads an entity from the database, discarding any local changes.
    /// </summary>
    /// <typeparam name="TEntity">The type of entity to reload</typeparam>
    /// <param name="entity">The entity to reload</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <remarks>
    /// This method is useful when:
    /// - You suspect another process has modified the entity
    /// - You want to refresh an entity after a failed save
    /// - You need the latest state from the database
    /// 
    /// Any unsaved changes to the entity will be lost.
    /// </remarks>
    Task ReloadEntityAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default)
        where TEntity : class;

    #endregion

    #region Domain Event Management

    /// <summary>
    /// Gets all domain events that have been raised by entities in this unit of work.
    /// These events will be dispatched when SaveChanges is called.
    /// </summary>
    /// <remarks>
    /// Domain events are collected from entities that implement IHasDomainEvents.
    /// They are typically dispatched after successful persistence to ensure
    /// that event handlers see the committed state of the database.
    /// </remarks>
    IReadOnlyCollection<IDomainEvent> PendingDomainEvents { get; }

    /// <summary>
    /// Manually dispatches all pending domain events without saving changes.
    /// This is useful for testing scenarios or when you need fine-grained control
    /// over when events are processed.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <remarks>
    /// After calling this method, the events will be cleared from entities
    /// and will not be dispatched again during SaveChanges.
    /// 
    /// Use this method carefully as it can lead to events being processed
    /// before changes are persisted, which might violate consistency assumptions.
    /// </remarks>
    Task DispatchDomainEventsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears all pending domain events without dispatching them.
    /// This can be useful in error scenarios where you don't want events to be processed.
    /// </summary>
    void ClearDomainEvents();

    #endregion

    #region Batch Operations

    /// <summary>
    /// Executes multiple operations as a single batch to improve performance.
    /// This is useful when you have many similar operations to perform.
    /// </summary>
    /// <param name="batchOperation">The batch operation to execute</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The result of the batch operation</returns>
    /// <remarks>
    /// Batch operations can significantly improve performance when dealing with
    /// large numbers of entities by reducing database round trips.
    /// 
    /// Example usage:
    /// var result = await unitOfWork.ExecuteBatchAsync(async (batch) =>
    /// {
    ///     foreach (var user in users)
    ///     {
    ///         batch.Add(user);
    ///     }
    ///     return users.Count;
    /// });
    /// </remarks>
    Task<TResult> ExecuteBatchAsync<TResult>(Func<IBatchOperation, Task<TResult>> batchOperation, CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes a batch operation without returning a result.
    /// </summary>
    /// <param name="batchOperation">The batch operation to execute</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    Task ExecuteBatchAsync(Func<IBatchOperation, Task> batchOperation, CancellationToken cancellationToken = default);

    #endregion

    #region Concurrency and Locking

    /// <summary>
    /// Sets the timeout for database operations.
    /// This helps prevent long-running operations from blocking the system.
    /// </summary>
    /// <param name="timeout">The timeout duration</param>
    /// <remarks>
    /// Setting an appropriate timeout is important for:
    /// - Preventing deadlocks from lasting too long
    /// - Ensuring responsive user experience
    /// - Meeting SLA requirements
    /// - Allowing proper error handling for slow operations
    /// </remarks>
    void SetCommandTimeout(TimeSpan timeout);

    /// <summary>
    /// Enables optimistic concurrency checking for the specified entity type.
    /// This helps detect concurrent modifications of the same entity.
    /// </summary>
    /// <typeparam name="TEntity">The entity type to enable concurrency checking for</typeparam>
    /// <remarks>
    /// Optimistic concurrency works by:
    /// 1. Storing a version/timestamp when an entity is loaded
    /// 2. Checking the version when saving changes
    /// 3. Throwing a concurrency exception if the version has changed
    /// 
    /// This is the preferred approach for most scenarios as it doesn't hold locks.
    /// </remarks>
    void EnableOptimisticConcurrency<TEntity>() where TEntity : class;

    /// <summary>
    /// Refreshes all tracked entities from the database to get the latest values.
    /// This can be useful after a concurrency conflict to get the current state.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    Task RefreshAllEntitiesAsync(CancellationToken cancellationToken = default);

    #endregion

    #region Audit and Diagnostics

    /// <summary>
    /// Gets detailed information about the current state of the unit of work.
    /// This is useful for debugging, monitoring, and diagnostics.
    /// </summary>
    /// <remarks>
    /// The diagnostic information includes:
    /// - Number of tracked entities by state (added, modified, deleted)
    /// - List of pending domain events
    /// - Transaction status
    /// - Performance metrics (if available)
    /// </remarks>
    UnitOfWorkDiagnostics GetDiagnostics();

    /// <summary>
    /// Event raised when entities are about to be saved.
    /// This provides a hook for custom validation, auditing, or other cross-cutting concerns.
    /// </summary>
    /// <remarks>
    /// Subscribers to this event can:
    /// - Perform additional validation
    /// - Apply audit information
    /// - Log changes for compliance
    /// - Cancel the save operation by throwing an exception
    /// 
    /// The event is raised before any changes are sent to the database,
    /// so entities can still be modified at this point.
    /// </remarks>
    event EventHandler<SavingChangesEventArgs>? SavingChanges;

    /// <summary>
    /// Event raised after entities have been successfully saved.
    /// This provides a hook for notifications, cache invalidation, or other post-save operations.
    /// </summary>
    /// <remarks>
    /// This event is raised after changes have been committed to the database
    /// but before domain events are dispatched. Subscribers can:
    /// - Invalidate caches
    /// - Send notifications
    /// - Update search indexes
    /// - Perform cleanup operations
    /// 
    /// If any event handler throws an exception, it will not rollback the database changes,
    /// but it will prevent domain events from being dispatched.
    /// </remarks>
    event EventHandler<SavedChangesEventArgs>? SavedChanges;

    #endregion
}
