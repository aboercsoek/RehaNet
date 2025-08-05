//--------------------------------------------------------------------------
// File:    IIntegrationDomainEvent.cs
// Content:	Definition of interface IIntegrationDomainEvent
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------
#region Using directives

#endregion

namespace RehaNet.SharedKernel.Domain
{
    /// <summary>
    /// Interface for domain events that cross bounded context boundaries.
    /// These events might be published to external systems or other bounded contexts.
    /// </summary>
    /// <remarks>
    /// Integration events are different from domain events:
    /// - Domain events are internal to a bounded context
    /// - Integration events cross bounded context boundaries
    /// - Integration events often have different schemas optimized for external consumption
    /// - Integration events might need additional security or serialization considerations
    /// </remarks>
    public interface IIntegrationDomainEvent : IDomainEvent
    {
        /// <summary>
        /// Gets the name of the bounded context that published this event.
        /// This helps consumers understand the source and context of the event.
        /// </summary>
        string SourceBoundedContext { get; }

        /// <summary>
        /// Gets the list of target bounded contexts or external systems that should receive this event.
        /// Empty collection means the event should be published to all subscribers.
        /// </summary>
        IReadOnlyCollection<string> TargetBoundedContexts { get; }

        /// <summary>
        /// Gets the schema identifier for this integration event.
        /// This can be used by consumers to understand the event structure and validate compatibility.
        /// </summary>
        string SchemaId { get; }
    }
}
