//--------------------------------------------------------------------------
// File:    IEventSourcedDomainEvent.cs
// Content:	Definition of interface IEventSourcedDomainEvent
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


namespace RehaNet.SharedKernel.Domain
{
    /// <summary>
    /// Interface for domain events that support event sourcing scenarios.
    /// These events can be used to reconstruct aggregate state from an event stream.
    /// </summary>
    /// <remarks>
    /// Event sourcing requires events to:
    /// - Contain all information needed to reconstruct state
    /// - Be immutable once persisted
    /// - Have a clear ordering (sequence number)
    /// - Be replayable to rebuild aggregate state
    /// </remarks>
    public interface IEventSourcedDomainEvent : IDomainEvent
    {
        /// <summary>
        /// Gets the sequence number of this event within the aggregate's event stream.
        /// This ensures proper ordering when replaying events to reconstruct aggregate state.
        /// </summary>
        long SequenceNumber { get; }

        /// <summary>
        /// Gets the version of the aggregate after this event was applied.
        /// This is used for concurrency control and optimistic locking.
        /// </summary>
        long AggregateVersion { get; }

        /// <summary>
        /// Gets the causation ID that links this event to the command or event that caused it.
        /// This helps in building causal chains and understanding event relationships.
        /// </summary>
        Guid? CausationId { get; }

        /// <summary>
        /// Gets the correlation ID that groups related events together across aggregates.
        /// This is useful for tracking business processes that span multiple aggregates.
        /// </summary>
        Guid? CorrelationId { get; }
    }
}
