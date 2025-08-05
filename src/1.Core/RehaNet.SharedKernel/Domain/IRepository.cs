//--------------------------------------------------------------------------
// File:    IRepository.cs
// Content:	Definition of interface IRepository
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

using RehaNet.SharedKernel.Common;
using RehaNet.SharedKernel.Specifications;
using System.Linq.Expressions;

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Generic repository interface following the Repository pattern from Domain-Driven Design (DDD).
/// Provides a contract for data access operations while keeping the domain layer independent
/// from infrastructure concerns like databases, ORMs, or external data sources.
/// </summary>
/// <typeparam name="TEntity">The entity type that this repository manages</typeparam>
/// <typeparam name="TId">The type of the entity's identifier</typeparam>
/// <remarks>
/// The Repository pattern serves several important purposes:
/// 
/// 1. **Abstraction**: Isolates domain logic from data access implementation details
/// 2. **Testability**: Enables easy mocking and unit testing of domain logic
/// 3. **Flexibility**: Allows switching between different data storage technologies
/// 4. **Consistency**: Provides a uniform interface for data operations across all entities
/// 5. **Domain Focus**: Keeps data access concerns separate from business logic
/// 
/// This interface defines the contract that will be implemented in the Infrastructure layer,
/// typically using Entity Framework Core, but could be implemented with any data access technology.
/// 
/// Key Design Decisions:
/// - Generic design allows reuse across all entity types
/// - Async/await pattern for scalable I/O operations
/// - CancellationToken support for request cancellation
/// - Expression-based querying for type-safe filtering
/// - Pagination support for large datasets
/// - Specification pattern integration for complex queries
/// </remarks>
public interface IRepository<TEntity, in TId>
    where TEntity : Entity<TId>
    where TId : notnull
{
    #region Basic CRUD Operations

    /// <summary>
    /// Gets an entity by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the entity</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The entity if found, null otherwise</returns>
    /// <remarks>
    /// This method should return null if the entity doesn't exist, rather than throwing an exception.
    /// For scenarios where you expect the entity to exist, use GetByIdAsync combined with null checking,
    /// or create a separate GetRequiredByIdAsync method that throws when not found.
    /// </remarks>
    Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an entity by its identifier and throws an exception if not found.
    /// This is useful when you expect the entity to exist and want to fail fast if it doesn't.
    /// </summary>
    /// <param name="id">The unique identifier of the entity</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The entity</returns>
    /// <exception cref="EntityNotFoundException">Thrown when the entity is not found</exception>
    Task<TEntity> GetRequiredByIdAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all entities of this type.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>A read-only collection of all entities</returns>
    /// <remarks>
    /// Use this method carefully with large datasets. Consider using GetPagedAsync or FindAsync
    /// with filtering for better performance and memory usage.
    /// 
    /// The returned collection is read-only to prevent accidental modifications.
    /// Any changes to entities should go through the Update/Remove methods.
    /// </remarks>
    Task<IReadOnlyCollection<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new entity to the repository.
    /// The entity will be persisted when the Unit of Work is saved.
    /// </summary>
    /// <param name="entity">The entity to add</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <remarks>
    /// This method typically just marks the entity for insertion.
    /// The actual database insertion happens when SaveChanges is called on the Unit of Work.
    /// 
    /// The entity should be in a valid state before calling this method.
    /// Consider calling entity.EnsureValidState() before adding.
    /// </remarks>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds multiple entities to the repository in a single operation.
    /// This can be more efficient than calling AddAsync multiple times.
    /// </summary>
    /// <param name="entities">The entities to add</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing entity in the repository.
    /// The changes will be persisted when the Unit of Work is saved.
    /// </summary>
    /// <param name="entity">The entity to update</param>
    /// <remarks>
    /// This method typically marks the entity as modified.
    /// Some ORM implementations may track changes automatically.
    /// 
    /// The entity should exist in the repository and be in a valid state.
    /// Consider calling entity.EnsureValidState() before updating.
    /// </remarks>
    void Update(TEntity entity);

    /// <summary>
    /// Updates multiple entities in the repository.
    /// </summary>
    /// <param name="entities">The entities to update</param>
    void UpdateRange(IEnumerable<TEntity> entities);

    /// <summary>
    /// Removes an entity from the repository.
    /// The entity will be deleted when the Unit of Work is saved.
    /// </summary>
    /// <param name="entity">The entity to remove</param>
    /// <remarks>
    /// This method marks the entity for deletion.
    /// The actual database deletion happens when SaveChanges is called on the Unit of Work.
    /// 
    /// Consider implementing soft delete for entities that should be kept for audit purposes.
    /// </remarks>
    void Remove(TEntity entity);

    /// <summary>
    /// Removes an entity by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to remove</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>True if the entity was found and removed, false if not found</returns>
    Task<bool> RemoveByIdAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes multiple entities from the repository.
    /// </summary>
    /// <param name="entities">The entities to remove</param>
    void RemoveRange(IEnumerable<TEntity> entities);

    #endregion

    #region Querying Operations

    /// <summary>
    /// Finds entities that match the specified predicate.
    /// </summary>
    /// <param name="predicate">Expression that defines the filtering criteria</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>A collection of entities matching the criteria</returns>
    /// <remarks>
    /// This method allows type-safe querying using LINQ expressions.
    /// The expression will be translated to the appropriate query language (SQL, etc.).
    /// 
    /// Example usage:
    /// var activeUsers = await userRepository.FindAsync(u => u.IsActive);
    /// var recentUsers = await userRepository.FindAsync(u => u.CreatedAt > DateTime.UtcNow.AddDays(-30));
    /// </remarks>
    Task<IReadOnlyCollection<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds the first entity that matches the specified predicate.
    /// </summary>
    /// <param name="predicate">Expression that defines the filtering criteria</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The first matching entity, or null if none found</returns>
    Task<TEntity?> FindFirstAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a single entity that matches the specified predicate.
    /// Throws an exception if more than one entity matches.
    /// </summary>
    /// <param name="predicate">Expression that defines the filtering criteria</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The single matching entity, or null if none found</returns>
    /// <exception cref="InvalidOperationException">Thrown when more than one entity matches</exception>
    Task<TEntity?> FindSingleAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if any entity matches the specified predicate.
    /// </summary>
    /// <param name="predicate">Expression that defines the filtering criteria</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>True if any entity matches, false otherwise</returns>
    /// <remarks>
    /// This method is more efficient than using FindAsync when you only need to know
    /// if matching entities exist, as it can stop at the first match.
    /// </remarks>
    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts the number of entities that match the specified predicate.
    /// </summary>
    /// <param name="predicate">Expression that defines the filtering criteria</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The count of matching entities</returns>
    Task<int> CountAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the total count of all entities of this type.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The total count of entities</returns>
    Task<int> CountAsync(CancellationToken cancellationToken = default);

    #endregion

    #region Pagination Operations

    /// <summary>
    /// Gets a paginated result of entities with optional filtering and sorting.
    /// </summary>
    /// <param name="pageNumber">The page number (1-based)</param>
    /// <param name="pageSize">The number of items per page</param>
    /// <param name="predicate">Optional filtering criteria</param>
    /// <param name="orderBy">Optional sorting criteria</param>
    /// <param name="includeProperties">Optional properties to include (for eager loading)</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>A paginated result containing the entities and pagination metadata</returns>
    /// <remarks>
    /// This method is essential for handling large datasets efficiently.
    /// It returns both the requested page of data and metadata about the pagination
    /// (total count, page count, etc.).
    /// 
    /// Example usage:
    /// var result = await userRepository.GetPagedAsync(
    ///     pageNumber: 1,
    ///     pageSize: 20,
    ///     predicate: u => u.IsActive,
    ///     orderBy: q => q.OrderBy(u => u.LastName).ThenBy(u => u.FirstName));
    /// </remarks>
    Task<PagedResult<TEntity>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        string[]? includeProperties = null,
        CancellationToken cancellationToken = default);

    #endregion

    #region Specification Pattern Support

    /// <summary>
    /// Finds entities that satisfy the given specification.
    /// </summary>
    /// <param name="specification">The specification that defines the criteria</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>A collection of entities that satisfy the specification</returns>
    /// <remarks>
    /// The Specification pattern allows for complex, reusable query logic
    /// that can be combined and tested independently.
    /// 
    /// Example usage:
    /// var spec = new ActiveUsersWithRecentLoginSpecification();
    /// var users = await userRepository.FindAsync(spec);
    /// </remarks>
    Task<IReadOnlyCollection<TEntity>> FindAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a paginated result of entities that satisfy the given specification.
    /// </summary>
    /// <param name="specification">The specification that defines the criteria</param>
    /// <param name="pageNumber">The page number (1-based)</param>
    /// <param name="pageSize">The number of items per page</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>A paginated result of entities that satisfy the specification</returns>
    Task<PagedResult<TEntity>> FindPagedAsync(
        ISpecification<TEntity> specification,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts entities that satisfy the given specification.
    /// </summary>
    /// <param name="specification">The specification that defines the criteria</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The count of entities that satisfy the specification</returns>
    Task<int> CountAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default);

    #endregion

    #region Advanced Operations

    /// <summary>
    /// Executes a custom query and returns entities.
    /// This provides an escape hatch for complex queries that can't be expressed
    /// through the standard repository methods.
    /// </summary>
    /// <param name="queryBuilder">Function that builds the query</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The result of the custom query</returns>
    /// <remarks>
    /// Use this method sparingly, as it can break the abstraction provided by the repository.
    /// It's intended for complex queries that would be inefficient to express through
    /// the standard methods.
    /// 
    /// Example usage:
    /// var result = await repository.QueryAsync(query => 
    ///     query.Where(u => u.IsActive)
    ///          .GroupBy(u => u.Department)
    ///          .Select(g => new { Department = g.Key, Count = g.Count() }));
    /// </remarks>
    Task<IReadOnlyCollection<TResult>> QueryAsync<TResult>(
        Func<IQueryable<TEntity>, IQueryable<TResult>> queryBuilder,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Refreshes an entity from the data source, discarding any local changes.
    /// </summary>
    /// <param name="entity">The entity to refresh</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <remarks>
    /// This method is useful when you need to reload an entity's state from the database,
    /// for example, after another process might have modified it.
    /// Any unsaved changes to the entity will be lost.
    /// </remarks>
    Task RefreshAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Detaches an entity from the change tracking context.
    /// After calling this method, changes to the entity will not be tracked.
    /// </summary>
    /// <param name="entity">The entity to detach</param>
    /// <remarks>
    /// This method is useful for read-only scenarios where you don't want
    /// the overhead of change tracking, or when you need to prevent
    /// accidental modifications.
    /// </remarks>
    void Detach(TEntity entity);

    /// <summary>
    /// Attaches an entity to the change tracking context.
    /// This is useful when you have an entity from another context
    /// that you want to update or delete.
    /// </summary>
    /// <param name="entity">The entity to attach</param>
    /// <remarks>
    /// Use this method when you have an entity that was loaded from
    /// a different context or was previously detached, and you want
    /// to make changes to it.
    /// </remarks>
    void Attach(TEntity entity);

    #endregion

    #region Bulk Operations

    /// <summary>
    /// Executes a bulk update operation on entities matching the predicate.
    /// This is more efficient than loading entities and updating them individually.
    /// </summary>
    /// <param name="predicate">Expression that defines which entities to update</param>
    /// <param name="updateExpression">Expression that defines how to update the entities</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The number of entities affected</returns>
    /// <remarks>
    /// Bulk operations bypass change tracking and execute directly against the data source.
    /// This means domain events won't be raised and entity validation won't occur.
    /// Use with caution and ensure business rules are maintained.
    /// 
    /// Example usage:
    /// var affectedCount = await repository.BulkUpdateAsync(
    ///     u => u.LastLoginAt < DateTime.UtcNow.AddYears(-1),
    ///     u => new User { IsActive = false });
    /// </remarks>
    Task<int> BulkUpdateAsync(
        Expression<Func<TEntity, bool>> predicate,
        Expression<Func<TEntity, TEntity>> updateExpression,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes a bulk delete operation on entities matching the predicate.
    /// This is more efficient than loading entities and deleting them individually.
    /// </summary>
    /// <param name="predicate">Expression that defines which entities to delete</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>The number of entities deleted</returns>
    /// <remarks>
    /// Bulk operations bypass change tracking and execute directly against the data source.
    /// This means domain events won't be raised and cascade deletes may not work as expected.
    /// Use with caution and ensure referential integrity is maintained.
    /// </remarks>
    Task<int> BulkDeleteAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    #endregion
}


