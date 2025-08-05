//--------------------------------------------------------------------------
// File:    ISensitiveDomainEvent.cs
// Content:	Definition of interface ISensitiveDomainEvent
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Interface for domain events that contain sensitive information.
/// These events might need special handling for privacy, encryption, or access control.
/// </summary>
/// <remarks>
/// Sensitive domain events require special consideration:
/// - They might contain PII (Personally Identifiable Information)
/// - They might need encryption at rest and in transit
/// - They might have specific retention policies
/// - They might need access control restrictions
/// - They might need to be anonymized or pseudonymized
/// </remarks>
public interface ISensitiveDomainEvent : IDomainEvent
{
    /// <summary>
    /// Gets the sensitivity level of this event.
    /// This can be used to determine appropriate handling, storage, and access controls.
    /// </summary>
    DataSensitivityLevel SensitivityLevel { get; }

    /// <summary>
    /// Gets the data subjects (e.g., user IDs) whose personal data is contained in this event.
    /// This is important for GDPR compliance and data subject rights.
    /// </summary>
    IReadOnlyCollection<string> DataSubjects { get; }

    /// <summary>
    /// Gets the retention period for this event.
    /// After this period, the event should be deleted or anonymized according to data protection regulations.
    /// </summary>
    TimeSpan? RetentionPeriod { get; }
}
