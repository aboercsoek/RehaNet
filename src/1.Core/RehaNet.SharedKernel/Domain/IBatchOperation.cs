//--------------------------------------------------------------------------
// File:    IBatchOperation.cs
// Content:	Definition of interface IBatchOperation
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Interface for batch operations within a Unit of Work.
/// Provides methods for performing bulk operations efficiently.
/// </summary>
public interface IBatchOperation
{
    /// <summary>
    /// Adds an entity to the batch for insertion.
    /// </summary>
    /// <typeparam name="TEntity">The type of entity</typeparam>
    /// <param name="entity">The entity to add</param>
    void Add<TEntity>(TEntity entity) where TEntity : class;

    /// <summary>
    /// Adds multiple entities to the batch for insertion.
    /// </summary>
    /// <typeparam name="TEntity">The type of entities</typeparam>
    /// <param name="entities">The entities to add</param>
    void AddRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;

    /// <summary>
    /// Updates an entity in the batch.
    /// </summary>
    /// <typeparam name="TEntity">The type of entity</typeparam>
    /// <param name="entity">The entity to update</param>
    void Update<TEntity>(TEntity entity) where TEntity : class;

    /// <summary>
    /// Updates multiple entities in the batch.
    /// </summary>
    /// <typeparam name="TEntity">The type of entities</typeparam>
    /// <param name="entities">The entities to update</param>
    void UpdateRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;

    /// <summary>
    /// Removes an entity from the batch (marks for deletion).
    /// </summary>
    /// <typeparam name="TEntity">The type of entity</typeparam>
    /// <param name="entity">The entity to remove</param>
    void Remove<TEntity>(TEntity entity) where TEntity : class;

    /// <summary>
    /// Removes multiple entities from the batch (marks for deletion).
    /// </summary>
    /// <typeparam name="TEntity">The type of entities</typeparam>
    /// <param name="entities">The entities to remove</param>
    void RemoveRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;

    /// <summary>
    /// Gets the number of operations in this batch.
    /// </summary>
    int OperationCount { get; }

    /// <summary>
    /// Executes all operations in the batch.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The number of entities affected</returns>
    Task<int> ExecuteAsync(CancellationToken cancellationToken = default);
}
