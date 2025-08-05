//--------------------------------------------------------------------------
// File:    DomainEventFactory.cs
// Content:	Implementation of class DomainEventFactory
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Static factory class for creating domain events with common patterns.
/// Provides convenience methods for creating events with standard metadata.
/// </summary>
/// <remarks>
/// This factory class simplifies the creation of domain events by providing
/// methods that automatically include common metadata like correlation IDs,
/// user context, and timestamps. This promotes consistency across the application
/// and reduces boilerplate code in domain entities.
/// </remarks>
public static class DomainEventFactory
{
    /// <summary>
    /// Creates metadata dictionary with standard correlation and user context information.
    /// </summary>
    /// <param name="correlationId">Correlation ID for request tracing</param>
    /// <param name="userId">ID of the user who initiated the action</param>
    /// <param name="userAgent">User agent string from the request</param>
    /// <param name="ipAddress">IP address of the client</param>
    /// <param name="sessionId">Session ID for the user</param>
    /// <param name="additionalMetadata">Additional custom metadata</param>
    /// <returns>A read-only dictionary containing the metadata</returns>
    public static IReadOnlyDictionary<string, object> CreateStandardMetadata(
        Guid? correlationId = null,
        string? userId = null,
        string? userAgent = null,
        string? ipAddress = null,
        string? sessionId = null,
        IDictionary<string, object>? additionalMetadata = null)
    {
        var metadata = new Dictionary<string, object>();

        if (correlationId.HasValue)
            metadata["CorrelationId"] = correlationId.Value;

        if (!string.IsNullOrEmpty(userId))
            metadata["UserId"] = userId;

        if (!string.IsNullOrEmpty(userAgent))
            metadata["UserAgent"] = userAgent;

        if (!string.IsNullOrEmpty(ipAddress))
            metadata["IPAddress"] = ipAddress;

        if (!string.IsNullOrEmpty(sessionId))
            metadata["SessionId"] = sessionId;

        // Add timestamp for when metadata was created
        metadata["MetadataCreatedAt"] = DateTime.UtcNow;

        // Add additional metadata if provided
        if (additionalMetadata != null)
        {
            foreach (var (key, value) in additionalMetadata)
            {
                metadata[key] = value;
            }
        }

        return metadata.AsReadOnly();
    }

    /// <summary>
    /// Creates metadata dictionary from extracted request context information.
    /// This method can be used when request context has already been extracted
    /// by infrastructure components and passed to the domain layer.
    /// </summary>
    /// <param name="requestContext">Pre-extracted request context information</param>
    /// <param name="additionalMetadata">Additional custom metadata</param>
    /// <returns>A read-only dictionary containing the metadata</returns>
    /// <remarks>
    /// This method maintains clean architecture by accepting pre-extracted context
    /// rather than depending on infrastructure types like HttpContext.
    /// The extraction should be done in the infrastructure layer.
    /// </remarks>
    public static IReadOnlyDictionary<string, object> CreateMetadataFromRequestContext(
        RequestContext? requestContext = null,
        IDictionary<string, object>? additionalMetadata = null)
    {
        if (requestContext == null)
        {
            return CreateStandardMetadata(additionalMetadata: additionalMetadata);
        }

        return CreateStandardMetadata(
            correlationId: requestContext.CorrelationId,
            userId: requestContext.UserId,
            userAgent: requestContext.UserAgent,
            ipAddress: requestContext.IPAddress,
            sessionId: requestContext.SessionId,
            additionalMetadata: additionalMetadata);
    }
}

