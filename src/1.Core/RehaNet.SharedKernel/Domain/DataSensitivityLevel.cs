//--------------------------------------------------------------------------
// File:    DataSensitivityLevel.cs
// Content:	Definition of enumeration DataSensitivityLevel
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Enumeration of data sensitivity levels for domain events.
/// Used to classify events based on the sensitivity of the data they contain.
/// </summary>
public enum DataSensitivityLevel
{
    /// <summary>
    /// Public information that can be freely shared and has no privacy implications.
    /// Examples: Product information, public announcements, system status events
    /// </summary>
    Public = 0,

    /// <summary>
    /// Internal information that should only be shared within the organization.
    /// Examples: Business metrics, internal process events, non-personal operational data
    /// </summary>
    Internal = 1,

    /// <summary>
    /// Confidential information that has limited access requirements.
    /// Examples: Business plans, financial data, employee information (non-PII)
    /// </summary>
    Confidential = 2,

    /// <summary>
    /// Restricted information that requires special authorization to access.
    /// Examples: Personal identifiable information (PII), health records, financial account details
    /// </summary>
    Restricted = 3,

    /// <summary>
    /// Highly sensitive information with the strictest access controls.
    /// Examples: Payment card data, social security numbers, medical diagnoses
    /// </summary>
    HighlySensitive = 4
}
