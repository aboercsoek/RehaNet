//--------------------------------------------------------------------------
// File:    ErrorType.cs
// Content:	Definition of enumeration ErrorType
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Common;

/// <summary>
/// Enumeration of error types used to categorize errors in the RehaNet system.
/// </summary>
/// <remarks>
/// Error types help in:
/// - Routing errors to appropriate handlers
/// - Applying consistent HTTP status codes
/// - Logging and monitoring error patterns
/// - Implementing retry logic based on error type
/// - User experience decisions (show vs hide details)
/// </remarks>
public enum ErrorType
{
    /// <summary>
    /// No error occurred (successful operation).
    /// </summary>
    None = 0,

    /// <summary>
    /// General error that doesn't fit into other categories.
    /// </summary>
    General = 1,

    /// <summary>
    /// Validation error (e.g., invalid input, failed business rules).
    /// Typically maps to HTTP 400 Bad Request.
    /// </summary>
    Validation = 2,

    /// <summary>
    /// Resource not found error.
    /// Typically maps to HTTP 404 Not Found.
    /// </summary>
    NotFound = 3,

    /// <summary>
    /// Unauthorized access error (authentication failed).
    /// Typically maps to HTTP 401 Unauthorized.
    /// </summary>
    Unauthorized = 4,

    /// <summary>
    /// Forbidden access error (authorization failed).
    /// Typically maps to HTTP 403 Forbidden.
    /// </summary>
    Forbidden = 5,

    /// <summary>
    /// Conflict error (e.g., duplicate resource, concurrent modification).
    /// Typically maps to HTTP 409 Conflict.
    /// </summary>
    Conflict = 6,

    /// <summary>
    /// Internal system error (e.g., database error, unexpected exception).
    /// Typically maps to HTTP 500 Internal Server Error.
    /// </summary>
    Internal = 7,

    /// <summary>
    /// External service error (e.g., third-party API failure).
    /// Typically maps to HTTP 502 Bad Gateway or 503 Service Unavailable.
    /// </summary>
    External = 8,

    /// <summary>
    /// Business rule violation error.
    /// Typically maps to HTTP 422 Unprocessable Entity.
    /// </summary>
    BusinessRule = 9,

    /// <summary>
    /// Rate limiting error.
    /// Typically maps to HTTP 429 Too Many Requests.
    /// </summary>
    RateLimit = 10,

    /// <summary>
    /// Timeout error.
    /// Typically maps to HTTP 408 Request Timeout or 504 Gateway Timeout.
    /// </summary>
    Timeout = 11
}

