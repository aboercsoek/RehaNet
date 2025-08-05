//--------------------------------------------------------------------------
// File:    Entity.cs
// Content:	Implementation of class Entity
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

using System.ComponentModel.DataAnnotations.Schema;

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Base class for all domain entities in the RehaNet system.
/// Implements the Entity pattern from Domain-Driven Design (DDD).
/// Provides common functionality like identity, equality comparison, and audit fields.
/// </summary>
/// <typeparam name="TId">The type of the entity identifier (e.g., Guid, int, custom value object)</typeparam>
/// <remarks>
/// This class follows DDD principles:
/// - Entities have identity and are compared by their ID, not by their properties
/// - Entities are mutable (unlike Value Objects)
/// - Entities encapsulate business logic and maintain invariants
/// - Entities can raise domain events to communicate changes
/// </remarks>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = new();

    /// <summary>
    /// Gets the unique identifier of the entity
    /// </summary>
    /// <remarks>
    /// The ID should be immutable once set. For new entities, this might be set 
    /// by the infrastructure layer (e.g., database) or by a domain factory method.
    /// </remarks>
    public TId Id { get; protected set; } = default!;

    /// <summary>
    /// Gets the timestamp when the entity was created
    /// </summary>
    /// <remarks>
    /// This field is automatically set when the entity is constructed.
    /// It provides audit information and can be used for business logic that depends on creation time.
    /// </remarks>
    public DateTime CreatedAt { get; protected set; }

    /// <summary>
    /// Gets the timestamp when the entity was last modified
    /// </summary>
    /// <remarks>
    /// This field is null for newly created entities and gets updated whenever MarkAsModified is called.
    /// Typically updated by the infrastructure layer during persistence operations.
    /// </remarks>
    public DateTime? ModifiedAt { get; protected set; }

    /// <summary>
    /// Gets the identifier of the user who created this entity
    /// </summary>
    /// <remarks>
    /// This provides audit trail information. The format depends on your authentication system
    /// (could be username, email, user ID, etc.).
    /// </remarks>
    public string? CreatedBy { get; protected set; }

    /// <summary>
    /// Gets the identifier of the user who last modified this entity
    /// </summary>
    /// <remarks>
    /// Updated whenever MarkAsModified is called with a modifiedBy parameter.
    /// Null for entities that have never been modified after creation.
    /// </remarks>
    public string? ModifiedBy { get; protected set; }

    /// <summary>
    /// Gets the collection of domain events raised by this entity
    /// </summary>
    /// <remarks>
    /// Domain events represent something that happened in the domain that domain experts care about.
    /// These events are typically processed after the entity is persisted to maintain consistency.
    /// The collection is read-only to prevent external manipulation.
    /// </remarks>
    [NotMapped] // This property should not be persisted to the database
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the Entity class with the specified identifier
    /// </summary>
    /// <param name="id">The unique identifier for this entity</param>
    /// <exception cref="ArgumentNullException">Thrown when id is null</exception>
    /// <remarks>
    /// This constructor is typically called by domain factory methods or by derived classes.
    /// The CreatedAt timestamp is automatically set to the current UTC time.
    /// </remarks>
    protected Entity(TId id)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id), "Entity ID cannot be null");
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Parameterless constructor for infrastructure use (e.g., Entity Framework)
    /// </summary>
    /// <remarks>
    /// This constructor is protected to prevent direct instantiation from outside the domain.
    /// It's primarily used by ORM frameworks that require parameterless constructors.
    /// When using this constructor, ensure the ID is set before the entity is used.
    /// </remarks>
    protected Entity()
    {
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the modification timestamp and user information
    /// </summary>
    /// <param name="modifiedBy">The identifier of the user making the modification</param>
    /// <remarks>
    /// This method should be called whenever the entity's state changes.
    /// It's typically called by the infrastructure layer during persistence operations,
    /// but can also be called explicitly in domain logic when tracking modifications is important.
    /// </remarks>
    public virtual void MarkAsModified(string? modifiedBy = null)
    {
        ModifiedAt = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
    }

    /// <summary>
    /// Sets the creation audit information for this entity
    /// </summary>
    /// <param name="createdBy">The identifier of the user who created this entity</param>
    /// <param name="createdAt">The timestamp when the entity was created (optional, defaults to current time)</param>
    /// <remarks>
    /// This method is typically called by domain factory methods or the infrastructure layer
    /// when creating new entities. It should only be called once per entity lifecycle.
    /// </remarks>
    public virtual void SetCreationAudit(string? createdBy, DateTime? createdAt = null)
    {
        // Only allow setting creation audit once
        if (CreatedBy is not null)
        {
            throw new InvalidOperationException("Creation audit information can only be set once");
        }

        CreatedBy = createdBy;
        if (createdAt.HasValue)
        {
            CreatedAt = createdAt.Value;
        }
    }

    /// <summary>
    /// Adds a domain event to this entity
    /// </summary>
    /// <param name="domainEvent">The domain event to add</param>
    /// <exception cref="ArgumentNullException">Thrown when domainEvent is null</exception>
    /// <remarks>
    /// Domain events are used to implement the Domain Event pattern.
    /// They represent something significant that happened in the domain.
    /// Events are typically processed after the entity is persisted to ensure consistency.
    /// </remarks>
    public virtual void AddDomainEvent(IDomainEvent domainEvent)
    {
        if (domainEvent is null)
        {
            throw new ArgumentNullException(nameof(domainEvent), "Domain event cannot be null");
        }

        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Removes a specific domain event from this entity
    /// </summary>
    /// <param name="domainEvent">The domain event to remove</param>
    /// <exception cref="ArgumentNullException">Thrown when domainEvent is null</exception>
    /// <remarks>
    /// This method is typically used by the infrastructure layer after processing events,
    /// or in unit tests when you need to verify specific events were raised.
    /// </remarks>
    public virtual void RemoveDomainEvent(IDomainEvent domainEvent)
    {
        if (domainEvent is null)
        {
            throw new ArgumentNullException(nameof(domainEvent), "Domain event cannot be null");
        }

        _domainEvents.Remove(domainEvent);
    }

    /// <summary>
    /// Clears all domain events from this entity
    /// </summary>
    /// <remarks>
    /// This method is typically called by the infrastructure layer after all domain events
    /// have been processed and dispatched. It prevents events from being processed multiple times.
    /// </remarks>
    public virtual void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    /// <summary>
    /// Determines whether this entity has any pending domain events
    /// </summary>
    /// <returns>True if the entity has domain events, false otherwise</returns>
    /// <remarks>
    /// This method is useful for infrastructure components that need to check
    /// if an entity has events that need to be processed.
    /// </remarks>
    public virtual bool HasDomainEvents()
    {
        return _domainEvents.Count > 0;
    }

    #region Equality Implementation

    /// <summary>
    /// Determines whether the specified entity is equal to the current entity
    /// </summary>
    /// <param name="other">The entity to compare with the current entity</param>
    /// <returns>True if the specified entity is equal to the current entity; otherwise, false</returns>
    /// <remarks>
    /// Entities are considered equal if they are of the same type and have the same ID.
    /// This follows the DDD principle that entities are identified by their identity, not their attributes.
    /// </remarks>
    public virtual bool Equals(Entity<TId>? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        // Two entities are equal if they have the same ID and are of the same type
        // We check the type to avoid issues with inheritance hierarchies
        return GetType() == other.GetType() &&
               EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    /// <summary>
    /// Determines whether the specified object is equal to the current entity
    /// </summary>
    /// <param name="obj">The object to compare with the current entity</param>
    /// <returns>True if the specified object is equal to the current entity; otherwise, false</returns>
    public override bool Equals(object? obj)
    {
        return obj is Entity<TId> entity && Equals(entity);
    }

    /// <summary>
    /// Returns a hash code for the current entity
    /// </summary>
    /// <returns>A hash code for the current entity</returns>
    /// <remarks>
    /// The hash code is based on the entity's ID and type to ensure consistency with equality comparison.
    /// </remarks>
    public override int GetHashCode()
    {
        return HashCode.Combine(GetType(), EqualityComparer<TId>.Default.GetHashCode(Id));
    }

    /// <summary>
    /// Determines whether two entities are equal
    /// </summary>
    /// <param name="left">The first entity to compare</param>
    /// <param name="right">The second entity to compare</param>
    /// <returns>True if the entities are equal; otherwise, false</returns>
    public static bool operator ==(Entity<TId>? left, Entity<TId>? right)
    {
        return Equals(left, right);
    }

    /// <summary>
    /// Determines whether two entities are not equal
    /// </summary>
    /// <param name="left">The first entity to compare</param>
    /// <param name="right">The second entity to compare</param>
    /// <returns>True if the entities are not equal; otherwise, false</returns>
    public static bool operator !=(Entity<TId>? left, Entity<TId>? right)
    {
        return !Equals(left, right);
    }

    #endregion

    /// <summary>
    /// Returns a string representation of the entity
    /// </summary>
    /// <returns>A string containing the entity type and ID</returns>
    /// <remarks>
    /// This method is useful for debugging and logging purposes.
    /// It provides a clear representation of the entity without exposing sensitive data.
    /// </remarks>
    public override string ToString()
    {
        return $"{GetType().Name} [Id={Id}]";
    }

    /// <summary>
    /// Validates the entity's current state according to business rules
    /// </summary>
    /// <returns>A collection of validation errors, empty if the entity is valid</returns>
    /// <remarks>
    /// This method should be overridden in derived classes to implement entity-specific validation logic.
    /// It's called before persisting the entity to ensure data integrity.
    /// The base implementation returns no errors, assuming the entity is valid.
    /// </remarks>
    public virtual IEnumerable<string> Validate()
    {
        // Base implementation - no validation errors
        // Derived classes should override this method to provide specific validation logic
        return Enumerable.Empty<string>();
    }

    /// <summary>
    /// Checks if the entity is in a valid state and throws an exception if not
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the entity is in an invalid state</exception>
    /// <remarks>
    /// This method is useful for ensuring entity invariants are maintained.
    /// It can be called in business logic methods to verify the entity's state before operations.
    /// </remarks>
    public virtual void EnsureValidState()
    {
        var validationErrors = Validate().ToList();
        if (validationErrors.Any())
        {
            var errorMessage = string.Join("; ", validationErrors);
            throw new InvalidOperationException($"Entity {GetType().Name} is in an invalid state: {errorMessage}");
        }
    }
}