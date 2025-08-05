//--------------------------------------------------------------------------
// File:    Result.cs
// Content:	Implementation of struct Result
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Common;

/// <summary>
/// Represents the result of an operation that can either succeed or fail.
/// This implements the Result pattern to provide explicit error handling
/// and avoid throwing exceptions for expected failure scenarios.
/// </summary>
/// <remarks>
/// The Result pattern provides several benefits:
/// 
/// 1. **Explicit Error Handling**: Forces developers to handle both success and failure cases
/// 2. **Performance**: Avoids expensive exception throwing for expected failures
/// 3. **Functional Programming**: Enables railway-oriented programming patterns
/// 4. **Type Safety**: Compile-time guarantees about error handling
/// 5. **Composability**: Results can be chained and transformed
/// 
/// Usage Patterns:
/// - Use Result for operations that can fail due to business rules
/// - Use Result&lt;T&gt; for operations that return a value on success
/// - Chain operations using Map, Bind, and other functional methods
/// - Convert to/from exceptions only at application boundaries
/// 
/// Examples:
/// var result = Result.Success();
/// var valueResult = Result.Success(42);
/// var failureResult = Result.Failure("Operation failed");
/// </remarks>
public readonly struct Result : IEquatable<Result>
{
    private readonly bool _isSuccess;
    private readonly Error _error;

    /// <summary>
    /// Gets whether the result represents a successful operation.
    /// </summary>
    public bool IsSuccess => _isSuccess;

    /// <summary>
    /// Gets whether the result represents a failed operation.
    /// </summary>
    public bool IsFailure => !_isSuccess;

    /// <summary>
    /// Gets the error associated with a failed result.
    /// Throws InvalidOperationException if accessed on a successful result.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when accessing error on a successful result</exception>
    public Error Error
    {
        get
        {
            if (_isSuccess)
                throw new InvalidOperationException("Cannot access Error on a successful result");
            return _error;
        }
    }

    /// <summary>
    /// Private constructor for creating result instances.
    /// Use static factory methods Success() and Failure() instead.
    /// </summary>
    /// <param name="isSuccess">Whether the result is successful</param>
    /// <param name="error">The error for failed results</param>
    private Result(bool isSuccess, Error error)
    {
        _isSuccess = isSuccess;
        _error = error;
    }

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <returns>A result representing success</returns>
    public static Result Success() => new(true, Error.None);

    /// <summary>
    /// Creates a failed result with the specified error.
    /// </summary>
    /// <param name="error">The error that caused the failure</param>
    /// <returns>A result representing failure</returns>
    public static Result Failure(Error error) => new(false, error);

    /// <summary>
    /// Creates a failed result with the specified error message.
    /// </summary>
    /// <param name="errorMessage">The error message</param>
    /// <returns>A result representing failure</returns>
    public static Result Failure(string errorMessage) => new(false, Error.Create(errorMessage));

    /// <summary>
    /// Creates a failed result with the specified error code and message.
    /// </summary>
    /// <param name="errorCode">The error code</param>
    /// <param name="errorMessage">The error message</param>
    /// <returns>A result representing failure</returns>
    public static Result Failure(string errorCode, string errorMessage) =>
        new(false, Error.Create(errorCode, errorMessage));

    /// <summary>
    /// Creates a result based on a condition.
    /// </summary>
    /// <param name="condition">The condition to evaluate</param>
    /// <param name="error">The error to use if the condition is false</param>
    /// <returns>Success if condition is true, failure otherwise</returns>
    public static Result SuccessIf(bool condition, Error error) =>
        condition ? Success() : Failure(error);

    /// <summary>
    /// Creates a result based on a condition.
    /// </summary>
    /// <param name="condition">The condition to evaluate</param>
    /// <param name="errorMessage">The error message to use if the condition is false</param>
    /// <returns>Success if condition is true, failure otherwise</returns>
    public static Result SuccessIf(bool condition, string errorMessage) =>
        condition ? Success() : Failure(errorMessage);

    /// <summary>
    /// Creates a result based on the inverse of a condition.
    /// </summary>
    /// <param name="condition">The condition to evaluate (inverted)</param>
    /// <param name="error">The error to use if the condition is true</param>
    /// <returns>Success if condition is false, failure otherwise</returns>
    public static Result FailureIf(bool condition, Error error) =>
        condition ? Failure(error) : Success();

    /// <summary>
    /// Creates a result based on the inverse of a condition.
    /// </summary>
    /// <param name="condition">The condition to evaluate (inverted)</param>
    /// <param name="errorMessage">The error message to use if the condition is true</param>
    /// <returns>Success if condition is false, failure otherwise</returns>
    public static Result FailureIf(bool condition, string errorMessage) =>
        condition ? Failure(errorMessage) : Success();

    /// <summary>
    /// Executes an action if the result is successful.
    /// This provides a way to perform side effects only on success.
    /// </summary>
    /// <param name="action">The action to execute on success</param>
    /// <returns>The original result</returns>
    public Result OnSuccess(Action action)
    {
        if (_isSuccess)
            action();
        return this;
    }

    /// <summary>
    /// Executes an action if the result is a failure.
    /// This provides a way to perform side effects only on failure.
    /// </summary>
    /// <param name="action">The action to execute on failure</param>
    /// <returns>The original result</returns>
    public Result OnFailure(Action<Error> action)
    {
        if (!_isSuccess)
            action(_error);
        return this;
    }

    /// <summary>
    /// Transforms this result using the provided functions based on success or failure.
    /// </summary>
    /// <typeparam name="T">The type of the return value</typeparam>
    /// <param name="onSuccess">Function to execute if successful</param>
    /// <param name="onFailure">Function to execute if failed</param>
    /// <returns>The result of the appropriate function</returns>
    public T Match<T>(Func<T> onSuccess, Func<Error, T> onFailure) =>
        _isSuccess ? onSuccess() : onFailure(_error);

    /// <summary>
    /// Chains this result with another result-producing operation.
    /// The operation is only executed if this result is successful.
    /// </summary>
    /// <param name="func">The function to execute if this result is successful</param>
    /// <returns>The result of the function if successful, otherwise the original failure</returns>
    public Result Bind(Func<Result> func) =>
        _isSuccess ? func() : this;

    /// <summary>
    /// Chains this result with another result-producing operation that takes no parameters.
    /// The operation is only executed if this result is successful.
    /// </summary>
    /// <param name="func">The function to execute if this result is successful</param>
    /// <returns>The result of the function if successful, otherwise the original failure</returns>
    public Result<T> Bind<T>(Func<Result<T>> func) =>
        _isSuccess ? func() : Result<T>.Failure(_error);

    /// <summary>
    /// Transforms a successful result to a Result&lt;T&gt; with a value.
    /// </summary>
    /// <typeparam name="T">The type of the value</typeparam>
    /// <param name="value">The value to wrap in a successful result</param>
    /// <returns>A successful Result&lt;T&gt; with the value, or a failed result</returns>
    public Result<T> Map<T>(T value) =>
        _isSuccess ? Result<T>.Success(value) : Result<T>.Failure(_error);

    /// <summary>
    /// Combines multiple results into a single result.
    /// All results must be successful for the combined result to be successful.
    /// </summary>
    /// <param name="results">The results to combine</param>
    /// <returns>Success if all results are successful, otherwise the first failure</returns>
    public static Result Combine(params Result[] results)
    {
        foreach (var result in results)
        {
            if (result.IsFailure)
                return result;
        }
        return Success();
    }

    /// <summary>
    /// Combines multiple results into a single result.
    /// All results must be successful for the combined result to be successful.
    /// </summary>
    /// <param name="results">The results to combine</param>
    /// <returns>Success if all results are successful, otherwise the first failure</returns>
    public static Result Combine(IEnumerable<Result> results)
    {
        return Combine(results.ToArray());
    }

    /// <summary>
    /// Tries to execute a function and wraps the result in a Result.
    /// Exceptions are caught and converted to failure results.
    /// </summary>
    /// <param name="func">The function to execute</param>
    /// <returns>Success if the function executes without exception, otherwise failure</returns>
    public static Result Try(Action func)
    {
        try
        {
            func();
            return Success();
        }
        catch (Exception ex)
        {
            return Failure(Error.FromException(ex));
        }
    }

    /// <summary>
    /// Tries to execute an async function and wraps the result in a Result.
    /// Exceptions are caught and converted to failure results.
    /// </summary>
    /// <param name="func">The async function to execute</param>
    /// <returns>Success if the function executes without exception, otherwise failure</returns>
    public static async Task<Result> TryAsync(Func<Task> func)
    {
        try
        {
            await func();
            return Success();
        }
        catch (Exception ex)
        {
            return Failure(Error.FromException(ex));
        }
    }

    /// <summary>
    /// Converts this result to an exception if it represents a failure.
    /// </summary>
    /// <returns>The result if successful</returns>
    /// <exception cref="InvalidOperationException">Thrown if the result is a failure</exception>
    public Result EnsureSuccess()
    {
        if (IsFailure)
            throw new InvalidOperationException($"Result failed: {_error.Message}");
        return this;
    }

    #region Equality and Operators

    /// <summary>
    /// Determines whether two Result instances are equal.
    /// </summary>
    public bool Equals(Result other)
    {
        return _isSuccess == other._isSuccess &&
               (!_isSuccess || _error.Equals(other._error));
    }

    /// <summary>
    /// Determines whether the specified object is equal to the current Result.
    /// </summary>
    public override bool Equals(object? obj)
    {
        return obj is Result other && Equals(other);
    }

    /// <summary>
    /// Returns a hash code for the current Result.
    /// </summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(_isSuccess, _error);
    }

    /// <summary>
    /// Returns a string representation of the Result.
    /// </summary>
    public override string ToString()
    {
        return _isSuccess ? "Success" : $"Failure: {_error}";
    }

    /// <summary>
    /// Equality operator for Result instances.
    /// </summary>
    public static bool operator ==(Result left, Result right) => left.Equals(right);

    /// <summary>
    /// Inequality operator for Result instances.
    /// </summary>
    public static bool operator !=(Result left, Result right) => !left.Equals(right);

    /// <summary>
    /// Implicit conversion from Result to bool (IsSuccess).
    /// </summary>
    public static implicit operator bool(Result result) => result.IsSuccess;

    #endregion
}

