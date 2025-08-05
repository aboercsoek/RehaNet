//--------------------------------------------------------------------------
// File:    IDomainEvent.cs
// Content:	Definition of interface IDomainEvent
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Marker interface for all domain events in the RehaNet system.
/// Domain events represent something that happened in the domain that domain experts care about.
/// They are used to implement the Domain Event pattern from Domain-Driven Design (DDD).
/// </summary>
/// <remarks>
/// Domain Events serve several important purposes:
/// 
/// 1. **Decoupling**: They allow different parts of the system to react to domain changes
///    without tight coupling between modules.
/// 
/// 2. **Event-Driven Architecture**: They enable an event-driven architecture where
///    side effects can be handled asynchronously.
/// 
/// 3. **Audit Trail**: They provide a natural way to track what happened in the domain
///    for auditing and debugging purposes.
/// 
/// 4. **Integration**: They can be used to trigger integration events that cross
///    bounded context boundaries.
/// 
/// 5. **Business Logic Separation**: They allow separating core business logic from
///    side effects (like sending emails, updating read models, etc.).
/// 
/// Examples of Domain Events in RehaNet:
/// - UserCreatedEvent: When a new user is registered
/// - UserRoleAssignedEvent: When a role is assigned to a user
/// - DocumentUploadedEvent: When a document is uploaded to the library
/// - WhiteboardSessionStartedEvent: When a collaborative whiteboard session begins
/// - WhiteboardDrawingUpdatedEvent: When drawing changes are made on a whiteboard
/// 
/// Naming Convention:
/// Domain events should be named in past tense, describing what happened:
/// - Use "Event" suffix: UserCreatedEvent, OrderPlacedEvent
/// - Use past tense verbs: Created, Updated, Deleted, Assigned, etc.
/// - Be specific: UserPasswordChangedEvent (not UserUpdatedEvent)
/// </remarks>
public interface IDomainEvent
{
    /// <summary>
    /// Gets the unique identifier for this domain event instance.
    /// This ID can be used for deduplication, correlation, and tracking purposes.
    /// </summary>
    /// <remarks>
    /// The EventId is useful for:
    /// - Preventing duplicate processing of the same event
    /// - Correlating events across different systems
    /// - Debugging and troubleshooting event flows
    /// - Creating audit trails of event processing
    /// </remarks>
    Guid EventId { get; }

    /// <summary>
    /// Gets the UTC timestamp when this domain event occurred.
    /// This represents when the domain event was created, not when it was processed.
    /// </summary>
    /// <remarks>
    /// The OccurredAt timestamp is important for:
    /// - Ordering events chronologically
    /// - Implementing event replay scenarios
    /// - Audit trails and compliance reporting
    /// - Time-based business logic (e.g., "events older than X should be ignored")
    /// - Performance monitoring and debugging
    /// 
    /// Always use UTC time to avoid timezone-related issues in distributed systems.
    /// </remarks>
    DateTime OccurredAt { get; }

    /// <summary>
    /// Gets the version of the event schema.
    /// This is used for event versioning and backward compatibility when events evolve over time.
    /// </summary>
    /// <remarks>
    /// Event versioning is crucial for:
    /// - Maintaining backward compatibility when event structure changes
    /// - Supporting gradual migration of event consumers
    /// - Enabling event store replay with mixed event versions
    /// - Documentation of event evolution over time
    /// 
    /// Version should follow semantic versioning principles:
    /// - 1.0 for initial version
    /// - 1.1 for backward-compatible additions
    /// - 2.0 for breaking changes
    /// </remarks>
    string Version { get; }

    /// <summary>
    /// Gets the name of the aggregate type that raised this event.
    /// This helps in routing and filtering events based on their source.
    /// </summary>
    /// <remarks>
    /// The AggregateType is useful for:
    /// - Event filtering and routing in event handlers
    /// - Organizing events by their source aggregate
    /// - Building aggregate-specific projections
    /// - Debugging and monitoring aggregate behavior
    /// 
    /// Examples: "User", "Document", "WhiteboardSession", "LibraryItem"
    /// </remarks>
    string AggregateType { get; }

    /// <summary>
    /// Gets the identifier of the specific aggregate instance that raised this event.
    /// This links the event back to the specific entity that generated it.
    /// </summary>
    /// <remarks>
    /// The AggregateId is essential for:
    /// - Reconstructing aggregate state from events (Event Sourcing)
    /// - Filtering events for a specific aggregate instance
    /// - Maintaining referential integrity in event streams
    /// - Correlation between events from the same aggregate
    /// 
    /// This should be the string representation of the aggregate's ID,
    /// regardless of the actual ID type (Guid, int, custom value object).
    /// </remarks>
    string AggregateId { get; }

    /// <summary>
    /// Gets optional metadata associated with this domain event.
    /// This can include correlation IDs, user context, or other contextual information.
    /// </summary>
    /// <remarks>
    /// Metadata is useful for:
    /// - Correlation IDs for tracking requests across services
    /// - User context (who triggered the event)
    /// - Security context and permissions
    /// - Request tracing and debugging information
    /// - Custom business context specific to your domain
    /// 
    /// Common metadata keys:
    /// - "CorrelationId": For request correlation
    /// - "UserId": Who initiated the action
    /// - "UserAgent": What client initiated the action
    /// - "IPAddress": Where the action came from
    /// - "SessionId": User session information
    /// </remarks>
    IReadOnlyDictionary<string, object> Metadata { get; }
}
