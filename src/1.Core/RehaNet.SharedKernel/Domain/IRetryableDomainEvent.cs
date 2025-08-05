//--------------------------------------------------------------------------
// File:    IRetryableDomainEvent.cs
// Content:	Definition of interface IRetryableDomainEvent
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Extended interface for domain events that can be retried.
/// Some domain events might need retry logic if their processing fails.
/// </summary>
/// <remarks>
/// This interface is useful for events that:
/// - Trigger external API calls that might fail
/// - Require network communication
/// - Have dependencies that might be temporarily unavailable
/// - Need guaranteed delivery semantics
/// </remarks>
public interface IRetryableDomainEvent : IDomainEvent
{
    /// <summary>
    /// Gets the maximum number of retry attempts for this event.
    /// After this number of failures, the event should be moved to a dead letter queue.
    /// </summary>
    int MaxRetryAttempts { get; }

    /// <summary>
    /// Gets the current retry attempt number (0 for first attempt).
    /// </summary>
    int RetryAttempt { get; }

    /// <summary>
    /// Gets the delay between retry attempts.
    /// This can be used to implement exponential backoff strategies.
    /// </summary>
    TimeSpan RetryDelay { get; }

    /// <summary>
    /// Creates a new instance of this event with an incremented retry count.
    /// </summary>
    /// <returns>A new event instance with incremented retry attempt</returns>
    IRetryableDomainEvent WithIncrementedRetry();
}
