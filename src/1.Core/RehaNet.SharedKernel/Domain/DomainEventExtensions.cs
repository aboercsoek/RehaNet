//--------------------------------------------------------------------------
// File:    DomainEventExtensions.cs
// Content:	Implementation of class DomainEventExtensions
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Extension methods for working with domain events.
/// Provides utility methods for common domain event operations.
/// </summary>
public static class DomainEventExtensions
{
    /// <summary>
    /// Gets a human-readable description of the domain event.
    /// </summary>
    /// <param name="domainEvent">The domain event</param>
    /// <returns>A descriptive string about the event</returns>
    public static string GetDescription(this IDomainEvent domainEvent)
    {
        var eventType = domainEvent.GetType().Name;
        return $"{eventType} for {domainEvent.AggregateType}[{domainEvent.AggregateId}] " +
               $"at {domainEvent.OccurredAt:yyyy-MM-dd HH:mm:ss} UTC " +
               $"(EventId: {domainEvent.EventId:N})";
    }

    /// <summary>
    /// Checks if the domain event occurred within a specified time window.
    /// </summary>
    /// <param name="domainEvent">The domain event</param>
    /// <param name="timeWindow">The time window to check</param>
    /// <returns>True if the event occurred within the time window</returns>
    public static bool OccurredWithin(this IDomainEvent domainEvent, TimeSpan timeWindow)
    {
        var cutoff = DateTime.UtcNow - timeWindow;
        return domainEvent.OccurredAt >= cutoff;
    }

    /// <summary>
    /// Gets metadata value of a specific type.
    /// </summary>
    /// <typeparam name="T">The type of the metadata value</typeparam>
    /// <param name="domainEvent">The domain event</param>
    /// <param name="key">The metadata key</param>
    /// <returns>The metadata value if found and of correct type, otherwise default</returns>
    public static T? GetMetadata<T>(this IDomainEvent domainEvent, string key)
    {
        if (domainEvent.Metadata.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }

        return default;
    }

    /// <summary>
    /// Checks if the domain event has specific metadata.
    /// </summary>
    /// <param name="domainEvent">The domain event</param>
    /// <param name="key">The metadata key to check</param>
    /// <returns>True if the metadata key exists</returns>
    public static bool HasMetadata(this IDomainEvent domainEvent, string key)
    {
        return domainEvent.Metadata.ContainsKey(key);
    }

    /// <summary>
    /// Gets the correlation ID from the domain event metadata.
    /// </summary>
    /// <param name="domainEvent">The domain event</param>
    /// <returns>The correlation ID if found, otherwise null</returns>
    public static Guid? GetCorrelationId(this IDomainEvent domainEvent)
    {
        return domainEvent.GetMetadata<Guid>("CorrelationId");
    }

    /// <summary>
    /// Gets the user ID from the domain event metadata.
    /// </summary>
    /// <param name="domainEvent">The domain event</param>
    /// <returns>The user ID if found, otherwise null</returns>
    public static string? GetUserId(this IDomainEvent domainEvent)
    {
        return domainEvent.GetMetadata<string>("UserId");
    }

    /// <summary>
    /// Checks if the domain event is related to a specific aggregate instance.
    /// </summary>
    /// <param name="domainEvent">The domain event</param>
    /// <param name="aggregateType">The aggregate type to check</param>
    /// <param name="aggregateId">The aggregate ID to check</param>
    /// <returns>True if the event is related to the specified aggregate</returns>
    public static bool IsRelatedTo(this IDomainEvent domainEvent, string aggregateType, string aggregateId)
    {
        return string.Equals(domainEvent.AggregateType, aggregateType, StringComparison.OrdinalIgnoreCase) &&
               string.Equals(domainEvent.AggregateId, aggregateId, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Creates a copy of the domain event with additional metadata.
    /// Note: This only works for events that support metadata modification.
    /// </summary>
    /// <param name="domainEvent">The original domain event</param>
    /// <param name="key">The metadata key to add</param>
    /// <param name="value">The metadata value to add</param>
    /// <returns>Information about the metadata that would be added</returns>
    /// <remarks>
    /// Since domain events are immutable, this method returns information
    /// about what metadata would be added rather than modifying the event.
    /// Use this for logging or diagnostic purposes.
    /// </remarks>
    public static (string Key, object Value) CreateMetadataEntry(this IDomainEvent domainEvent, string key, object value)
    {
        return (key, value);
    }

    /// <summary>
    /// Validates that a domain event has all required fields populated.
    /// </summary>
    /// <param name="domainEvent">The domain event to validate</param>
    /// <returns>A list of validation errors, empty if valid</returns>
    public static IEnumerable<string> Validate(this IDomainEvent domainEvent)
    {
        var errors = new List<string>();

        if (domainEvent.EventId == Guid.Empty)
            errors.Add("EventId cannot be empty");

        if (domainEvent.OccurredAt == DateTime.MinValue)
            errors.Add("OccurredAt must be set");

        if (string.IsNullOrWhiteSpace(domainEvent.Version))
            errors.Add("Version cannot be null or empty");

        if (string.IsNullOrWhiteSpace(domainEvent.AggregateType))
            errors.Add("AggregateType cannot be null or empty");

        if (string.IsNullOrWhiteSpace(domainEvent.AggregateId))
            errors.Add("AggregateId cannot be null or empty");

        // Validate that OccurredAt is not in the future (with small tolerance for clock skew)
        if (domainEvent.OccurredAt > DateTime.UtcNow.AddMinutes(1))
            errors.Add("OccurredAt cannot be in the future");

        return errors;
    }

    /// <summary>
    /// Gets the age of the domain event (time since it occurred).
    /// </summary>
    /// <param name="domainEvent">The domain event</param>
    /// <returns>The age of the event</returns>
    public static TimeSpan GetAge(this IDomainEvent domainEvent)
    {
        return DateTime.UtcNow - domainEvent.OccurredAt;
    }

    /// <summary>
    /// Checks if the domain event is considered stale (older than specified threshold).
    /// </summary>
    /// <param name="domainEvent">The domain event</param>
    /// <param name="threshold">The age threshold</param>
    /// <returns>True if the event is older than the threshold</returns>
    public static bool IsStale(this IDomainEvent domainEvent, TimeSpan threshold)
    {
        return domainEvent.GetAge() > threshold;
    }
}


