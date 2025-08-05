//--------------------------------------------------------------------------
// File:    RequestContext.cs
// Content:	Implementation of record RequestContext
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Value object representing request context information extracted from infrastructure.
/// This maintains clean architecture by providing a domain-friendly representation
/// of request context without depending on infrastructure types.
/// </summary>
/// <param name="CorrelationId">Unique identifier for request correlation</param>
/// <param name="UserId">Identifier of the authenticated user</param>
/// <param name="UserAgent">User agent string from the request</param>
/// <param name="IPAddress">IP address of the client</param>
/// <param name="SessionId">Session identifier</param>
/// <param name="RequestId">Unique identifier for the request</param>
/// <param name="TraceId">Distributed tracing identifier</param>
/// <remarks>
/// This value object should be created in the infrastructure layer
/// (e.g., in middleware or controllers) by extracting information from
/// HttpContext, and then passed to the domain layer when needed.
/// 
/// Example creation in infrastructure:
/// var context = RequestContext.FromHttpContext(httpContext);
/// var metadata = DomainEventFactory.CreateMetadataFromRequestContext(context);
/// </remarks>
public sealed record RequestContext(
    Guid? CorrelationId = null,
    string? UserId = null,
    string? UserAgent = null,
    string? IPAddress = null,
    string? SessionId = null,
    Guid? RequestId = null,
    string? TraceId = null)
{
    /// <summary>
    /// Creates an empty request context with no values set.
    /// </summary>
    public static RequestContext Empty => new();

    /// <summary>
    /// Creates a request context with minimal required information.
    /// </summary>
    /// <param name="userId">The authenticated user ID</param>
    /// <param name="correlationId">Optional correlation ID</param>
    /// <returns>A new request context</returns>
    public static RequestContext Create(string userId, Guid? correlationId = null)
    {
        return new RequestContext(
            CorrelationId: correlationId ?? Guid.NewGuid(),
            UserId: userId);
    }

    /// <summary>
    /// Creates a request context for system operations (no user context).
    /// </summary>
    /// <param name="operationName">Name of the system operation</param>
    /// <returns>A new request context for system operations</returns>
    public static RequestContext ForSystemOperation(string operationName)
    {
        return new RequestContext(
            CorrelationId: Guid.NewGuid(),
            UserId: "system",
            UserAgent: $"RehaNet-System/{operationName}");
    }

    /// <summary>
    /// Creates a request context for background job operations.
    /// </summary>
    /// <param name="jobName">Name of the background job</param>
    /// <param name="jobId">Unique identifier for the job instance</param>
    /// <returns>A new request context for background jobs</returns>
    public static RequestContext ForBackgroundJob(string jobName, Guid? jobId = null)
    {
        return new RequestContext(
            CorrelationId: jobId ?? Guid.NewGuid(),
            UserId: "background-job",
            UserAgent: $"RehaNet-BackgroundJob/{jobName}");
    }

    /// <summary>
    /// Checks if this context represents an authenticated user.
    /// </summary>
    public bool IsAuthenticated => !string.IsNullOrEmpty(UserId) &&
                                   UserId != "system" &&
                                   UserId != "background-job";

    /// <summary>
    /// Checks if this context represents a system operation.
    /// </summary>
    public bool IsSystemOperation => UserId == "system";

    /// <summary>
    /// Checks if this context represents a background job.
    /// </summary>
    public bool IsBackgroundJob => UserId == "background-job";

    /// <summary>
    /// Gets a display name for the context (for logging purposes).
    /// </summary>
    public string DisplayName => UserId switch
    {
        "system" => "System Operation",
        "background-job" => "Background Job",
        null or "" => "Anonymous",
        _ => $"User: {UserId}"
    };

    /// <summary>
    /// Creates a new request context with updated correlation ID.
    /// </summary>
    /// <param name="correlationId">New correlation ID</param>
    /// <returns>Updated request context</returns>
    public RequestContext WithCorrelationId(Guid correlationId)
    {
        return this with { CorrelationId = correlationId };
    }

    /// <summary>
    /// Creates a new request context with updated user ID.
    /// </summary>
    /// <param name="userId">New user ID</param>
    /// <returns>Updated request context</returns>
    public RequestContext WithUserId(string userId)
    {
        return this with { UserId = userId };
    }

    /// <summary>
    /// Converts this request context to a metadata dictionary.
    /// </summary>
    /// <returns>Dictionary representation of the context</returns>
    public Dictionary<string, object> ToMetadata()
    {
        var metadata = new Dictionary<string, object>();

        if (CorrelationId.HasValue)
            metadata["CorrelationId"] = CorrelationId.Value;

        if (!string.IsNullOrEmpty(UserId))
            metadata["UserId"] = UserId;

        if (!string.IsNullOrEmpty(UserAgent))
            metadata["UserAgent"] = UserAgent;

        if (!string.IsNullOrEmpty(IPAddress))
            metadata["IPAddress"] = IPAddress;

        if (!string.IsNullOrEmpty(SessionId))
            metadata["SessionId"] = SessionId;

        if (RequestId.HasValue)
            metadata["RequestId"] = RequestId.Value;

        if (!string.IsNullOrEmpty(TraceId))
            metadata["TraceId"] = TraceId;

        metadata["ContextType"] = DisplayName;
        metadata["IsAuthenticated"] = IsAuthenticated;
        metadata["IsSystemOperation"] = IsSystemOperation;

        return metadata;
    }
}