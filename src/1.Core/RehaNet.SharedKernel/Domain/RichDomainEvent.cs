//--------------------------------------------------------------------------
// File:    RichDomainEvent.cs
// Content:	Implementation of record RichDomainEvent
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Rich base record for domain events with comprehensive metadata support.
/// Provides constructor parameters for common event properties including custom metadata.
/// </summary>
/// <param name="AggregateType">The name of the aggregate type that raised this event</param>
/// <param name="AggregateId">The string representation of the aggregate ID</param>
/// <param name="Version">The version of the event schema</param>
/// <param name="Metadata">Custom metadata associated with this event</param>
/// <remarks>
/// This base record is useful for events that need custom metadata or versioning.
/// It provides full control over all event properties while maintaining the
/// benefits of automatic EventId and OccurredAt generation.
/// 
/// Example usage:
/// public sealed record UserRoleAssignedEvent(
///     Guid UserId,
///     string RoleName,
///     string AssignedBy
/// ) : RichDomainEvent(
///     AggregateType: "User",
///     AggregateId: UserId.ToString(),
///     Version: "1.1",
///     Metadata: new Dictionary<string, object>
///     {
///         ["AssignedBy"] = AssignedBy,
///         ["RoleName"] = RoleName
///     });
/// </remarks>
public abstract record RichDomainEvent(
    string AggregateType,
    string AggregateId,
    string Version,
    IReadOnlyDictionary<string, object> Metadata) : DomainEvent(AggregateType, AggregateId)
{
    /// <summary>
    /// Gets the version of the event schema.
    /// Provided through the constructor parameter.
    /// </summary>
    public override string Version { get; } = Version ?? throw new ArgumentNullException(nameof(Version));

    /// <summary>
    /// Gets the metadata associated with this event.
    /// Provided through the constructor parameter.
    /// </summary>
    public override IReadOnlyDictionary<string, object> Metadata { get; } =
        Metadata ?? throw new ArgumentNullException(nameof(Metadata));
}
