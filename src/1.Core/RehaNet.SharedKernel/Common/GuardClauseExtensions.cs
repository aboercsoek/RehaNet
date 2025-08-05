//--------------------------------------------------------------------------
// File:    GuardClauseExtensions.cs
// Content:	Implementation of class GuardClauseExtensions
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace RehaNet.SharedKernel.Common;

/// <summary>
/// Contains guard clause extension methods for common validation scenarios.
/// This class provides a fluent interface for parameter and state validation.
/// </summary>
public sealed class GuardClauseExtensions
{
    #region Null Checks

    /// <summary>
    /// Throws ArgumentNullException if the value is null.
    /// </summary>
    /// <typeparam name="T">The type of the value to check</typeparam>
    /// <param name="value">The value to check for null</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original value if not null</returns>
    /// <exception cref="ArgumentNullException">Thrown when value is null</exception>
    [DebuggerStepThrough]
    [return: NotNull]
    public T Null<T>([NotNull] T? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null)
    {
        if (value is null)
        {
            throw new ArgumentNullException(parameterName, message ?? $"Parameter '{parameterName}' cannot be null.");
        }

        return value;
    }

    #endregion

    #region String Checks

    /// <summary>
    /// Throws ArgumentException if the string is null or empty.
    /// </summary>
    /// <param name="value">The string to check</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original string if not null or empty</returns>
    /// <exception cref="ArgumentException">Thrown when string is null or empty</exception>
    [DebuggerStepThrough]
    [return: NotNull]
    public string NullOrEmpty([NotNull] string? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw new ArgumentException(message ?? $"Parameter '{parameterName}' cannot be null or empty.", parameterName);
        }

        return value;
    }

    /// <summary>
    /// Throws ArgumentException if the string is null, empty, or contains only whitespace.
    /// </summary>
    /// <param name="value">The string to check</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original string if not null, empty, or whitespace</returns>
    /// <exception cref="ArgumentException">Thrown when string is null, empty, or whitespace</exception>
    [DebuggerStepThrough]
    [return: NotNull]
    public string NullOrWhiteSpace([NotNull] string? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(message ?? $"Parameter '{parameterName}' cannot be null, empty, or whitespace.", parameterName);
        }

        return value;
    }

    /// <summary>
    /// Throws ArgumentException if the string length is not within the specified range.
    /// </summary>
    /// <param name="value">The string to check</param>
    /// <param name="minLength">The minimum allowed length (inclusive)</param>
    /// <param name="maxLength">The maximum allowed length (inclusive)</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original string if length is within range</returns>
    /// <exception cref="ArgumentException">Thrown when string length is outside the specified range</exception>
    [DebuggerStepThrough]
    public string StringLength(string value, int minLength, int maxLength,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null)
    {
        Null(value, parameterName);

        if (value.Length < minLength || value.Length > maxLength)
        {
            throw new ArgumentException(
                message ?? $"Parameter '{parameterName}' must be between {minLength} and {maxLength} characters long. Actual length: {value.Length}.",
                parameterName);
        }

        return value;
    }

    #endregion

    #region Collection Checks

    /// <summary>
    /// Throws ArgumentException if the collection is null or empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection</typeparam>
    /// <param name="collection">The collection to check</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original collection if not null or empty</returns>
    /// <exception cref="ArgumentException">Thrown when collection is null or empty</exception>
    [DebuggerStepThrough]
    [return: NotNull]
    public IEnumerable<T> NullOrEmpty<T>([NotNull] IEnumerable<T>? collection,
        [CallerArgumentExpression(nameof(collection))] string? parameterName = null,
        string? message = null)
    {
        Null(collection, parameterName);

        if (!collection.Any())
        {
            throw new ArgumentException(message ?? $"Parameter '{parameterName}' cannot be an empty collection.", parameterName);
        }

        return collection;
    }

    /// <summary>
    /// Throws ArgumentException if the collection contains null elements.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection</typeparam>
    /// <param name="collection">The collection to check</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original collection if it contains no null elements</returns>
    /// <exception cref="ArgumentException">Thrown when collection contains null elements</exception>
    [DebuggerStepThrough]
    public IEnumerable<T> NullElements<T>([NotNull] IEnumerable<T?> collection,
        [CallerArgumentExpression(nameof(collection))] string? parameterName = null,
        string? message = null)
    {
        Null(collection, parameterName);

        var nullElements = collection.Select((item, index) => new { item, index })
                                    .Where(x => x.item is null)
                                    .Select(x => x.index)
                                    .ToList();

        if (nullElements.Any())
        {
            throw new ArgumentException(
                message ?? $"Parameter '{parameterName}' contains null elements at indices: {string.Join(", ", nullElements)}.",
                parameterName);
        }

        return collection.Where(x => x is not null).Cast<T>();
    }

    #endregion

    #region Numeric Range Checks

    /// <summary>
    /// Throws ArgumentOutOfRangeException if the value is outside the specified range.
    /// </summary>
    /// <typeparam name="T">The type of the value (must implement IComparable)</typeparam>
    /// <param name="value">The value to check</param>
    /// <param name="min">The minimum allowed value (inclusive)</param>
    /// <param name="max">The maximum allowed value (inclusive)</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original value if within range</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when value is outside the specified range</exception>
    [DebuggerStepThrough]
    public T OutOfRange<T>(T value, T min, T max,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null) where T : IComparable<T>
    {
        if (value.CompareTo(min) < 0 || value.CompareTo(max) > 0)
        {
            throw new ArgumentOutOfRangeException(parameterName,
                message ?? $"Parameter '{parameterName}' must be between {min} and {max}. Actual value: {value}.");
        }

        return value;
    }

    /// <summary>
    /// Throws ArgumentOutOfRangeException if the value is negative.
    /// </summary>
    /// <param name="value">The value to check</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original value if non-negative</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when value is negative</exception>
    [DebuggerStepThrough]
    public int Negative(int value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName,
                message ?? $"Parameter '{parameterName}' cannot be negative. Actual value: {value}.");
        }

        return value;
    }

    /// <summary>
    /// Throws ArgumentOutOfRangeException if the value is negative.
    /// </summary>
    /// <param name="value">The value to check</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original value if non-negative</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when value is negative</exception>
    [DebuggerStepThrough]
    public decimal Negative(decimal value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName,
                message ?? $"Parameter '{parameterName}' cannot be negative. Actual value: {value}.");
        }

        return value;
    }

    /// <summary>
    /// Throws ArgumentOutOfRangeException if the value is zero or negative.
    /// </summary>
    /// <param name="value">The value to check</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original value if positive</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when value is zero or negative</exception>
    [DebuggerStepThrough]
    public int ZeroOrNegative(int value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName,
                message ?? $"Parameter '{parameterName}' must be positive. Actual value: {value}.");
        }

        return value;
    }

    /// <summary>
    /// Throws ArgumentOutOfRangeException if the value is zero or negative.
    /// </summary>
    /// <param name="value">The value to check</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original value if positive</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when value is zero or negative</exception>
    [DebuggerStepThrough]
    public decimal ZeroOrNegative(decimal value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName,
                message ?? $"Parameter '{parameterName}' must be positive. Actual value: {value}.");
        }

        return value;
    }

    #endregion

    #region Guid Checks

    /// <summary>
    /// Throws ArgumentException if the Guid is empty (Guid.Empty).
    /// </summary>
    /// <param name="value">The Guid to check</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original Guid if not empty</returns>
    /// <exception cref="ArgumentException">Thrown when Guid is empty</exception>
    [DebuggerStepThrough]
    public Guid Empty(Guid value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException(message ?? $"Parameter '{parameterName}' cannot be an empty Guid.", parameterName);
        }

        return value;
    }

    #endregion

    #region Condition Checks

    /// <summary>
    /// Throws ArgumentException if the condition is false.
    /// </summary>
    /// <param name="condition">The condition to check</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">The error message to use if condition is false</param>
    /// <exception cref="ArgumentException">Thrown when condition is false</exception>
    [DebuggerStepThrough]
    public void InvalidCondition(bool condition,
        [CallerArgumentExpression(nameof(condition))] string? parameterName = null,
        string? message = null)
    {
        if (!condition)
        {
            throw new ArgumentException(message ?? $"Condition '{parameterName}' must be true.", parameterName);
        }
    }

    /// <summary>
    /// Throws InvalidOperationException if the condition is false.
    /// Use this for validating object state rather than parameters.
    /// </summary>
    /// <param name="condition">The condition to check</param>
    /// <param name="message">The error message to use if condition is false</param>
    /// <exception cref="InvalidOperationException">Thrown when condition is false</exception>
    [DebuggerStepThrough]
    public void InvalidState(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    #endregion

    #region Type Checks

    /// <summary>
    /// Throws ArgumentException if the value is not of the expected type.
    /// </summary>
    /// <typeparam name="T">The expected type</typeparam>
    /// <param name="value">The value to check</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The value cast to the expected type</returns>
    /// <exception cref="ArgumentException">Thrown when value is not of expected type</exception>
    [DebuggerStepThrough]
    [return: NotNull]
    public T InvalidType<T>([NotNull] object? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null)
    {
        Null(value, parameterName);

        if (value is not T result)
        {
            throw new ArgumentException(
                message ?? $"Parameter '{parameterName}' must be of type {typeof(T).Name}. Actual type: {value.GetType().Name}.",
                parameterName);
        }

        return result;
    }

    #endregion

    #region Email Validation

    /// <summary>
    /// Throws ArgumentException if the string is not a valid email format.
    /// </summary>
    /// <param name="email">The email string to validate</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original email if valid</returns>
    /// <exception cref="ArgumentException">Thrown when email format is invalid</exception>
    [DebuggerStepThrough]
    public string InvalidEmail(string email,
        [CallerArgumentExpression(nameof(email))] string? parameterName = null,
        string? message = null)
    {
        NullOrWhiteSpace(email, parameterName);

        try
        {
            var mailAddress = new System.Net.Mail.MailAddress(email);
            if (mailAddress.Address != email)
            {
                throw new ArgumentException(message ?? $"Parameter '{parameterName}' is not a valid email address.", parameterName);
            }
        }
        catch (FormatException)
        {
            throw new ArgumentException(message ?? $"Parameter '{parameterName}' is not a valid email address.", parameterName);
        }

        return email;
    }

    #endregion

    #region URL Validation

    /// <summary>
    /// Throws ArgumentException if the string is not a valid URL.
    /// </summary>
    /// <param name="url">The URL string to validate</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original URL if valid</returns>
    /// <exception cref="ArgumentException">Thrown when URL format is invalid</exception>
    [DebuggerStepThrough]
    public string InvalidUrl(string url,
        [CallerArgumentExpression(nameof(url))] string? parameterName = null,
        string? message = null)
    {
        NullOrWhiteSpace(url, parameterName);

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException(message ?? $"Parameter '{parameterName}' is not a valid HTTP/HTTPS URL.", parameterName);
        }

        return url;
    }

    #endregion

    #region Enum Validation

    /// <summary>
    /// Throws ArgumentException if the enum value is not defined.
    /// </summary>
    /// <typeparam name="T">The enum type</typeparam>
    /// <param name="value">The enum value to validate</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">Optional custom error message</param>
    /// <returns>The original enum value if valid</returns>
    /// <exception cref="ArgumentException">Thrown when enum value is not defined</exception>
    [DebuggerStepThrough]
    public T InvalidEnum<T>(T value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null) where T : struct, Enum
    {
        if (!Enum.IsDefined(typeof(T), value))
        {
            throw new ArgumentException(
                message ?? $"Parameter '{parameterName}' has an invalid value '{value}' for enum type {typeof(T).Name}.",
                parameterName);
        }

        return value;
    }

    #endregion

    #region Custom Validation

    /// <summary>
    /// Throws ArgumentException if the custom validation function returns false.
    /// </summary>
    /// <typeparam name="T">The type of the value to validate</typeparam>
    /// <param name="value">The value to validate</param>
    /// <param name="validationFunc">The custom validation function</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <param name="message">The error message to use if validation fails</param>
    /// <returns>The original value if validation passes</returns>
    /// <exception cref="ArgumentException">Thrown when validation fails</exception>
    [DebuggerStepThrough]
    public T InvalidValue<T>(T value, Func<T, bool> validationFunc,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null,
        string? message = null)
    {
        Null(validationFunc, nameof(validationFunc));

        if (!validationFunc(value))
        {
            throw new ArgumentException(message ?? $"Parameter '{parameterName}' failed custom validation.", parameterName);
        }

        return value;
    }

    /// <summary>
    /// Throws ArgumentException if the custom validation function returns false.
    /// This overload allows the validation function to provide a custom error message.
    /// </summary>
    /// <typeparam name="T">The type of the value to validate</typeparam>
    /// <param name="value">The value to validate</param>
    /// <param name="validationFunc">The custom validation function that returns success and optional error message</param>
    /// <param name="parameterName">The name of the parameter being validated</param>
    /// <returns>The original value if validation passes</returns>
    /// <exception cref="ArgumentException">Thrown when validation fails</exception>
    [DebuggerStepThrough]
    public T InvalidValue<T>(T value, Func<T, (bool IsValid, string? ErrorMessage)> validationFunc,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        Null(validationFunc, nameof(validationFunc));

        var (isValid, errorMessage) = validationFunc(value);
        if (!isValid)
        {
            throw new ArgumentException(
                errorMessage ?? $"Parameter '{parameterName}' failed custom validation.",
                parameterName);
        }

        return value;
    }

    #endregion
}

