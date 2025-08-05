//--------------------------------------------------------------------------
// File:    DomainEvent.cs
// Content:	Implementation of record DomainEventBase
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Abstract base record for all domain events in the RehaNet system.
/// Provides a concrete implementation of the IDomainEvent interface with common functionality
/// and sensible defaults for all domain event types.
/// </summary>
/// <remarks>
/// This base record implements the Domain Event pattern from Domain-Driven Design (DDD).
/// It provides:
/// 
/// 1. **Automatic Metadata Generation**: EventId and OccurredAt are automatically set
/// 2. **Immutability**: Records are immutable by default, ensuring events cannot be modified
/// 3. **Value Equality**: Events with the same data are considered equal
/// 4. **Consistent Structure**: All domain events follow the same basic structure
/// 5. **Extensibility**: Easy to extend with additional metadata
/// 
/// Design Decisions:
/// - Uses C# 9+ record syntax for conciseness and immutability
/// - EventId is generated automatically to ensure uniqueness
/// - OccurredAt uses UTC time to avoid timezone issues
/// - Version defaults to "1.0" but can be overridden for event evolution
/// - Metadata is optional and can be extended by derived events
/// 
/// Usage Patterns:
/// - Create specific domain events by inheriting from this base record
/// - Use positional parameters for core event data
/// - Override properties for custom behavior (version, metadata, etc.)
/// - Raise events from domain entities using the IHasDomainEvents interface
/// 
/// Example:
/// public sealed record UserCreatedEvent(
///     Guid UserId,
///     string Email,
///     string UserName
/// ) : DomainEventBase("User", UserId.ToString())
/// {
///     public override string Version => "2.0"; // Override for event evolution
/// }
/// </remarks>
public abstract record DomainEventBase : IDomainEvent
{
    /// <summary>
    /// Gets the unique identifier for this domain event instance.
    /// Automatically generated using Guid.NewGuid() to ensure uniqueness.
    /// </summary>
    public Guid EventId { get; } = Guid.NewGuid();

    /// <summary>
    /// Gets the UTC timestamp when this domain event occurred.
    /// Automatically set to the current UTC time when the event is created.
    /// </summary>
    public DateTime OccurredAt { get; } = DateTime.UtcNow;

    /// <summary>
    /// Gets the version of the event schema.
    /// Defaults to "1.0" but can be overridden by derived events for versioning support.
    /// </summary>
    /// <remarks>
    /// Event versioning is crucial for:
    /// - Backward compatibility when event schemas evolve
    /// - Supporting gradual migration of event consumers
    /// - Event store replay with mixed event versions
    /// - Documentation of event evolution
    /// 
    /// Version should follow semantic versioning:
    /// - "1.0" for initial version
    /// - "1.1" for backward-compatible additions  
    /// - "2.0" for breaking changes
    /// </remarks>
    public virtual string Version { get; } = "1.0";

    /// <summary>
    /// Gets the name of the aggregate type that raised this event.
    /// Must be provided by derived events to identify the source aggregate type.
    /// </summary>
    public abstract string AggregateType { get; }

    /// <summary>
    /// Gets the string representation of the aggregate identifier that raised this event.
    /// Must be provided by derived events to identify the specific aggregate instance.
    /// </summary>
    public abstract string AggregateId { get; }

    /// <summary>
    /// Gets optional metadata associated with this domain event.
    /// Defaults to an empty dictionary but can be overridden by derived events.
    /// </summary>
    /// <remarks>
    /// Common metadata includes:
    /// - "CorrelationId": For request correlation across services
    /// - "UserId": Who initiated the action that caused the event
    /// - "UserAgent": What client initiated the action
    /// - "IPAddress": Where the action originated
    /// - "SessionId": User session information
    /// - "RequestId": Unique identifier for the originating request
    /// </remarks>
    public virtual IReadOnlyDictionary<string, object> Metadata { get; } =
        new Dictionary<string, object>();
}
