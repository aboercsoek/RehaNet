//--------------------------------------------------------------------------
// File:    DomainEvent.cs
// Content:	Implementation of record DomainEvent
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Convenience base record for domain events that provides common aggregate information.
/// This version includes aggregate type and ID as constructor parameters for convenience.
/// </summary>
/// <param name="AggregateType">The name of the aggregate type that raised this event</param>
/// <param name="AggregateId">The string representation of the aggregate ID</param>
/// <remarks>
/// This base record is useful when you want to provide aggregate information
/// through constructor parameters rather than overriding properties.
/// It's particularly useful for simple events where aggregate type and ID
/// are known at construction time.
/// 
/// Example usage:
/// public sealed record UserEmailChangedEvent(
///     Guid UserId,
///     string OldEmail,
///     string NewEmail
/// ) : DomainEvent("User", UserId.ToString());
/// </remarks>
public abstract record DomainEvent(string AggregateType, string AggregateId) : DomainEventBase
{
    /// <summary>
    /// Gets the name of the aggregate type that raised this event.
    /// Provided through the constructor parameter.
    /// </summary>
    public override string AggregateType { get; } = AggregateType ?? throw new ArgumentNullException(nameof(AggregateType));

    /// <summary>
    /// Gets the string representation of the aggregate identifier.
    /// Provided through the constructor parameter.
    /// </summary>
    public override string AggregateId { get; } = AggregateId ?? throw new ArgumentNullException(nameof(AggregateId));
}
