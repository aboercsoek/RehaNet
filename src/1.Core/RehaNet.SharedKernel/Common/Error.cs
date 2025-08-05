//--------------------------------------------------------------------------
// File:    Error.cs
// Content:	Implementation of record Error
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Common;

/// <summary>
/// Represents an error in the RehaNet system.
/// This is a value object that encapsulates error information including code, message, and type.
/// Used in conjunction with the Result pattern to provide structured error handling.
/// </summary>
/// <param name="Code">A unique code identifying the type of error</param>
/// <param name="Message">A human-readable description of the error</param>
/// <param name="Type">The category/type of the error</param>
/// <remarks>
/// The Error record provides a structured way to represent failures in the system.
/// It supports different error types and can be extended with additional context.
/// 
/// Key Design Principles:
/// - Immutable: Errors cannot be modified once created
/// - Structured: Consistent format across the entire system
/// - Hierarchical: Support for error types and categories
/// - Contextual: Can include additional metadata
/// - Serializable: Can be easily serialized for APIs and logging
/// 
/// Usage Examples:
/// var error = Error.Validation("INVALID_EMAIL", "Email format is invalid");
/// var error = Error.NotFound("USER_NOT_FOUND", "User with ID 123 was not found");
/// var error = Error.FromException(exception);
/// </remarks>
public sealed record Error(string Code, string Message, ErrorType Type)
{
    /// <summary>
    /// Represents no error (successful operation).
    /// This is used as the default error value for successful results.
    /// </summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);

    /// <summary>
    /// Gets whether this error represents no error (successful operation).
    /// </summary>
    public bool IsNone => Type == ErrorType.None;

    /// <summary>
    /// Gets additional metadata associated with this error.
    /// Can include context like field names, validation details, etc.
    /// </summary>
    public IReadOnlyDictionary<string, object> Metadata { get; init; } =
        new Dictionary<string, object>();

    /// <summary>
    /// Gets the inner error that caused this error, if any.
    /// Useful for building error chains and maintaining context.
    /// </summary>
    public Error? InnerError { get; init; }

    /// <summary>
    /// Gets the timestamp when this error occurred.
    /// </summary>
    public DateTime OccurredAt { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// Gets the stack trace associated with this error, if available.
    /// Primarily used for errors created from exceptions.
    /// </summary>
    public string? StackTrace { get; init; }

    #region Factory Methods

    /// <summary>
    /// Creates a generic error with the specified message.
    /// </summary>
    /// <param name="message">The error message</param>
    /// <returns>A new error with type General</returns>
    public static Error Create(string message) =>
        new("GENERAL_ERROR", message, ErrorType.General);

    /// <summary>
    /// Creates an error with the specified code and message.
    /// </summary>
    /// <param name="code">The error code</param>
    /// <param name="message">The error message</param>
    /// <returns>A new error with type General</returns>
    public static Error Create(string code, string message) =>
        new(code, message, ErrorType.General);

    /// <summary>
    /// Creates an error with the specified code, message, and type.
    /// </summary>
    /// <param name="code">The error code</param>
    /// <param name="message">The error message</param>
    /// <param name="type">The error type</param>
    /// <returns>A new error</returns>
    public static Error Create(string code, string message, ErrorType type) =>
        new(code, message, type);

    /// <summary>
    /// Creates a validation error.
    /// </summary>
    /// <param name="code">The validation error code</param>
    /// <param name="message">The validation error message</param>
    /// <returns>A new validation error</returns>
    public static Error Validation(string code, string message) =>
        new(code, message, ErrorType.Validation);

    /// <summary>
    /// Creates a validation error with field-specific metadata.
    /// </summary>
    /// <param name="code">The validation error code</param>
    /// <param name="message">The validation error message</param>
    /// <param name="fieldName">The name of the field that failed validation</param>
    /// <returns>A new validation error with field metadata</returns>
    public static Error Validation(string code, string message, string fieldName) =>
        new(code, message, ErrorType.Validation)
        {
            Metadata = new Dictionary<string, object>
            {
                ["FieldName"] = fieldName,
                ["ErrorType"] = "FieldValidation"
            }
        };

    /// <summary>
    /// Creates a not found error.
    /// </summary>
    /// <param name="code">The not found error code</param>
    /// <param name="message">The not found error message</param>
    /// <returns>A new not found error</returns>
    public static Error NotFound(string code, string message) =>
        new(code, message, ErrorType.NotFound);

    /// <summary>
    /// Creates a not found error for a specific resource.
    /// </summary>
    /// <param name="resourceType">The type of resource that was not found</param>
    /// <param name="resourceId">The ID of the resource that was not found</param>
    /// <returns>A new not found error with resource metadata</returns>
    public static Error NotFound(string resourceType, object resourceId) =>
        new($"{resourceType.ToUpperInvariant()}_NOT_FOUND",
            $"{resourceType} with ID '{resourceId}' was not found",
            ErrorType.NotFound)
        {
            Metadata = new Dictionary<string, object>
            {
                ["ResourceType"] = resourceType,
                ["ResourceId"] = resourceId.ToString() ?? string.Empty
            }
        };

    /// <summary>
    /// Creates an unauthorized error.
    /// </summary>
    /// <param name="code">The unauthorized error code</param>
    /// <param name="message">The unauthorized error message</param>
    /// <returns>A new unauthorized error</returns>
    public static Error Unauthorized(string code, string message) =>
        new(code, message, ErrorType.Unauthorized);

    /// <summary>
    /// Creates a default unauthorized error.
    /// </summary>
    /// <returns>A new unauthorized error</returns>
    public static Error Unauthorized() =>
        new("UNAUTHORIZED", "You are not authorized to perform this action", ErrorType.Unauthorized);

    /// <summary>
    /// Creates a forbidden error.
    /// </summary>
    /// <param name="code">The forbidden error code</param>
    /// <param name="message">The forbidden error message</param>
    /// <returns>A new forbidden error</returns>
    public static Error Forbidden(string code, string message) =>
        new(code, message, ErrorType.Forbidden);

    /// <summary>
    /// Creates a default forbidden error.
    /// </summary>
    /// <returns>A new forbidden error</returns>
    public static Error Forbidden() =>
        new("FORBIDDEN", "Access to this resource is forbidden", ErrorType.Forbidden);

    /// <summary>
    /// Creates a conflict error.
    /// </summary>
    /// <param name="code">The conflict error code</param>
    /// <param name="message">The conflict error message</param>
    /// <returns>A new conflict error</returns>
    public static Error Conflict(string code, string message) =>
        new(code, message, ErrorType.Conflict);

    /// <summary>
    /// Creates an internal error.
    /// </summary>
    /// <param name="code">The internal error code</param>
    /// <param name="message">The internal error message</param>
    /// <returns>A new internal error</returns>
    public static Error Internal(string code, string message) =>
        new(code, message, ErrorType.Internal);

    /// <summary>
    /// Creates an internal error with a default message.
    /// </summary>
    /// <param name="code">The internal error code</param>
    /// <returns>A new internal error</returns>
    public static Error Internal(string code) =>
        new(code, "An internal error occurred", ErrorType.Internal);

    /// <summary>
    /// Creates an external error (from external services).
    /// </summary>
    /// <param name="code">The external error code</param>
    /// <param name="message">The external error message</param>
    /// <returns>A new external error</returns>
    public static Error External(string code, string message) =>
        new(code, message, ErrorType.External);

    /// <summary>
    /// Creates an external error with service information.
    /// </summary>
    /// <param name="serviceName">The name of the external service</param>
    /// <param name="message">The error message</param>
    /// <returns>A new external error with service metadata</returns>
    public static Error ExternalService(string serviceName, string message) =>
        new($"EXTERNAL_{serviceName.ToUpperInvariant()}_ERROR", message, ErrorType.External)
        {
            Metadata = new Dictionary<string, object>
            {
                ["ServiceName"] = serviceName,
                ["ErrorSource"] = "ExternalService"
            }
        };

    /// <summary>
    /// Creates an error from an exception.
    /// </summary>
    /// <param name="exception">The exception to create an error from</param>
    /// <returns>A new error based on the exception</returns>
    public static Error FromException(Exception exception) =>
        new("EXCEPTION", exception.Message, ErrorType.Internal)
        {
            StackTrace = exception.StackTrace,
            Metadata = new Dictionary<string, object>
            {
                ["ExceptionType"] = exception.GetType().Name,
                ["Source"] = exception.Source ?? string.Empty
            },
            InnerError = exception.InnerException != null ? FromException(exception.InnerException) : null
        };

    /// <summary>
    /// Creates a business rule violation error.
    /// </summary>
    /// <param name="ruleName">The name of the violated business rule</param>
    /// <param name="message">The error message describing the violation</param>
    /// <returns>A new business rule error</returns>
    public static Error BusinessRule(string ruleName, string message) =>
        new($"BUSINESS_RULE_{ruleName.ToUpperInvariant()}", message, ErrorType.BusinessRule)
        {
            Metadata = new Dictionary<string, object>
            {
                ["RuleName"] = ruleName,
                ["RuleType"] = "BusinessRule"
            }
        };

    #endregion

    #region Fluent Methods

    /// <summary>
    /// Creates a new error with additional metadata.
    /// </summary>
    /// <param name="key">The metadata key</param>
    /// <param name="value">The metadata value</param>
    /// <returns>A new error with the additional metadata</returns>
    public Error WithMetadata(string key, object value)
    {
        var newMetadata = new Dictionary<string, object>(Metadata) { [key] = value };
        return this with { Metadata = newMetadata };
    }

    /// <summary>
    /// Creates a new error with additional metadata.
    /// </summary>
    /// <param name="metadata">The metadata to add</param>
    /// <returns>A new error with the additional metadata</returns>
    public Error WithMetadata(IDictionary<string, object> metadata)
    {
        var newMetadata = new Dictionary<string, object>(Metadata);
        foreach (var (key, value) in metadata)
        {
            newMetadata[key] = value;
        }
        return this with { Metadata = newMetadata };
    }

    /// <summary>
    /// Creates a new error with an inner error.
    /// </summary>
    /// <param name="innerError">The inner error</param>
    /// <returns>A new error with the inner error</returns>
    public Error WithInnerError(Error innerError) => this with { InnerError = innerError };

    /// <summary>
    /// Creates a new error with a custom timestamp.
    /// </summary>
    /// <param name="occurredAt">When the error occurred</param>
    /// <returns>A new error with the specified timestamp</returns>
    public Error WithTimestamp(DateTime occurredAt) => this with { OccurredAt = occurredAt };

    #endregion

    #region Helper Methods

    /// <summary>
    /// Gets the metadata value for the specified key.
    /// </summary>
    /// <typeparam name="T">The type of the metadata value</typeparam>
    /// <param name="key">The metadata key</param>
    /// <returns>The metadata value if found and of correct type, otherwise default</returns>
    public T? GetMetadata<T>(string key)
    {
        if (Metadata.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }
        return default;
    }

    /// <summary>
    /// Checks if the error has metadata with the specified key.
    /// </summary>
    /// <param name="key">The metadata key to check</param>
    /// <returns>True if the metadata exists, false otherwise</returns>
    public bool HasMetadata(string key) => Metadata.ContainsKey(key);

    /// <summary>
    /// Gets all errors in the error chain (this error plus all inner errors).
    /// </summary>
    /// <returns>An enumerable of all errors in the chain</returns>
    public IEnumerable<Error> GetErrorChain()
    {
        var current = this;
        while (current != null && !current.IsNone)
        {
            yield return current;
            current = current.InnerError;
        }
    }

    /// <summary>
    /// Gets the root cause error (the innermost error in the chain).
    /// </summary>
    /// <returns>The root cause error</returns>
    public Error GetRootCause()
    {
        var current = this;
        while (current.InnerError != null)
        {
            current = current.InnerError;
        }
        return current;
    }

    /// <summary>
    /// Checks if this error or any inner error matches the specified predicate.
    /// </summary>
    /// <param name="predicate">The predicate to match against</param>
    /// <returns>True if any error in the chain matches the predicate</returns>
    public bool ContainsError(Func<Error, bool> predicate)
    {
        return GetErrorChain().Any(predicate);
    }

    /// <summary>
    /// Checks if this error or any inner error has the specified error code.
    /// </summary>
    /// <param name="code">The error code to check for</param>
    /// <returns>True if any error in the chain has the specified code</returns>
    public bool ContainsErrorCode(string code)
    {
        return ContainsError(error => string.Equals(error.Code, code, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Checks if this error or any inner error has the specified error type.
    /// </summary>
    /// <param name="type">The error type to check for</param>
    /// <returns>True if any error in the chain has the specified type</returns>
    public bool ContainsErrorType(ErrorType type)
    {
        return ContainsError(error => error.Type == type);
    }

    #endregion

    /// <summary>
    /// Returns a string representation of the error.
    /// </summary>
    /// <returns>A formatted string containing the error information</returns>
    public override string ToString()
    {
        var result = $"[{Type}] {Code}: {Message}";

        if (Metadata.Any())
        {
            var metadataStr = string.Join(", ", Metadata.Select(kvp => $"{kvp.Key}={kvp.Value}"));
            result += $" | Metadata: {metadataStr}";
        }

        if (InnerError != null)
        {
            result += $" | Inner: {InnerError}";
        }

        return result;
    }

    /// <summary>
    /// Converts the error to a dictionary representation.
    /// Useful for serialization and API responses.
    /// </summary>
    /// <returns>A dictionary representation of the error</returns>
    public Dictionary<string, object> ToDictionary()
    {
        var dict = new Dictionary<string, object>
        {
            ["code"] = Code,
            ["message"] = Message,
            ["type"] = Type.ToString(),
            ["occurredAt"] = OccurredAt.ToString("O") // ISO 8601 format
        };

        if (Metadata.Any())
        {
            dict["metadata"] = new Dictionary<string, object>(Metadata);
        }

        if (!string.IsNullOrEmpty(StackTrace))
        {
            dict["stackTrace"] = StackTrace;
        }

        if (InnerError != null)
        {
            dict["innerError"] = InnerError.ToDictionary();
        }

        return dict;
    }
}
