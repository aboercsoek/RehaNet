//--------------------------------------------------------------------------
// File:    Result_T.cs
// Content:	Implementation of struct Result<T>
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Common;

/// <summary>
/// Represents the result of an operation that can either succeed with a value or fail with an error.
/// This is the generic version of Result that carries a value on success.
/// </summary>
/// <typeparam name="T">The type of the value returned on success</typeparam>
/// <remarks>
/// Result&lt;T&gt; extends the Result pattern to include a value when the operation succeeds.
/// This is particularly useful for:
/// 
/// - Methods that return a value but can fail
/// - Database queries that might not find a record
/// - Parsing operations that might fail
/// - API calls that return data or errors
/// 
/// The value is only accessible when IsSuccess is true, enforcing proper error handling.
/// </remarks>
public readonly struct Result<T> : IEquatable<Result<T>>
{
    private readonly bool _isSuccess;
    private readonly T _value;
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
    /// Gets the value associated with a successful result.
    /// Throws InvalidOperationException if accessed on a failed result.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when accessing value on a failed result</exception>
    public T Value
    {
        get
        {
            if (!_isSuccess)
                throw new InvalidOperationException("Cannot access Value on a failed result");
            return _value;
        }
    }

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
    /// <param name="value">The value for successful results</param>
    /// <param name="error">The error for failed results</param>
    private Result(bool isSuccess, T value, Error error)
    {
        _isSuccess = isSuccess;
        _value = value;
        _error = error;
    }

    /// <summary>
    /// Creates a successful result with the specified value.
    /// </summary>
    /// <param name="value">The value to wrap</param>
    /// <returns>A result representing success with the value</returns>
    public static Result<T> Success(T value) => new(true, value, Error.None);

    /// <summary>
    /// Creates a failed result with the specified error.
    /// </summary>
    /// <param name="error">The error that caused the failure</param>
    /// <returns>A result representing failure</returns>
    public static Result<T> Failure(Error error) => new(false, default!, error);

    /// <summary>
    /// Creates a failed result with the specified error message.
    /// </summary>
    /// <param name="errorMessage">The error message</param>
    /// <returns>A result representing failure</returns>
    public static Result<T> Failure(string errorMessage) => new(false, default!, Error.Create(errorMessage));

    /// <summary>
    /// Creates a failed result with the specified error code and message.
    /// </summary>
    /// <param name="errorCode">The error code</param>
    /// <param name="errorMessage">The error message</param>
    /// <returns>A result representing failure</returns>
    public static Result<T> Failure(string errorCode, string errorMessage) =>
        new(false, default!, Error.Create(errorCode, errorMessage));

    /// <summary>
    /// Creates a result based on a condition, with a value if successful.
    /// </summary>
    /// <param name="condition">The condition to evaluate</param>
    /// <param name="value">The value to return if condition is true</param>
    /// <param name="error">The error to use if condition is false</param>
    /// <returns>Success with value if condition is true, failure otherwise</returns>
    public static Result<T> SuccessIf(bool condition, T value, Error error) =>
        condition ? Success(value) : Failure(error);

    /// <summary>
    /// Creates a result based on a condition, with a value if successful.
    /// </summary>
    /// <param name="condition">The condition to evaluate</param>
    /// <param name="value">The value to return if condition is true</param>
    /// <param name="errorMessage">The error message to use if condition is false</param>
    /// <returns>Success with value if condition is true, failure otherwise</returns>
    public static Result<T> SuccessIf(bool condition, T value, string errorMessage) =>
        condition ? Success(value) : Failure(errorMessage);

    /// <summary>
    /// Executes an action with the value if the result is successful.
    /// </summary>
    /// <param name="action">The action to execute with the value</param>
    /// <returns>The original result</returns>
    public Result<T> OnSuccess(Action<T> action)
    {
        if (_isSuccess)
            action(_value);
        return this;
    }

    /// <summary>
    /// Executes an action if the result is a failure.
    /// </summary>
    /// <param name="action">The action to execute on failure</param>
    /// <returns>The original result</returns>
    public Result<T> OnFailure(Action<Error> action)
    {
        if (!_isSuccess)
            action(_error);
        return this;
    }

    /// <summary>
    /// Transforms this result using the provided functions based on success or failure.
    /// </summary>
    /// <typeparam name="TResult">The type of the return value</typeparam>
    /// <param name="onSuccess">Function to execute with the value if successful</param>
    /// <param name="onFailure">Function to execute with the error if failed</param>
    /// <returns>The result of the appropriate function</returns>
    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<Error, TResult> onFailure) =>
        _isSuccess ? onSuccess(_value) : onFailure(_error);

    /// <summary>
    /// Transforms the value inside a successful result.
    /// </summary>
    /// <typeparam name="TResult">The type of the transformed value</typeparam>
    /// <param name="func">The transformation function</param>
    /// <returns>A result with the transformed value if successful, otherwise the original failure</returns>
    public Result<TResult> Map<TResult>(Func<T, TResult> func) =>
        _isSuccess ? Result<TResult>.Success(func(_value)) : Result<TResult>.Failure(_error);

    /// <summary>
    /// Chains this result with another result-producing operation.
    /// </summary>
    /// <typeparam name="TResult">The type of the result value</typeparam>
    /// <param name="func">The function to execute with the value if successful</param>
    /// <returns>The result of the function if successful, otherwise the original failure</returns>
    public Result<TResult> Bind<TResult>(Func<T, Result<TResult>> func) =>
        _isSuccess ? func(_value) : Result<TResult>.Failure(_error);

    /// <summary>
    /// Chains this result with a non-generic result operation.
    /// </summary>
    /// <param name="func">The function to execute with the value if successful</param>
    /// <returns>The result of the function if successful, otherwise the original failure</returns>
    public Result Bind(Func<T, Result> func) =>
        _isSuccess ? func(_value) : Result.Failure(_error);

    /// <summary>
    /// Gets the value if successful, otherwise returns the provided default value.
    /// </summary>
    /// <param name="defaultValue">The value to return if the result is a failure</param>
    /// <returns>The result value if successful, otherwise the default value</returns>
    public T GetValueOrDefault(T defaultValue = default!) =>
        _isSuccess ? _value : defaultValue;

    /// <summary>
    /// Gets the value if successful, otherwise computes and returns a default value.
    /// </summary>
    /// <param name="defaultValueFactory">Function to compute the default value</param>
    /// <returns>The result value if successful, otherwise the computed default value</returns>
    public T GetValueOrDefault(Func<Error, T> defaultValueFactory) =>
        _isSuccess ? _value : defaultValueFactory(_error);

    /// <summary>
    /// Tries to execute a function and wraps the result in a Result&lt;T&gt;.
    /// </summary>
    /// <param name="func">The function to execute</param>
    /// <returns>Success with the return value if executed without exception, otherwise failure</returns>
    public static Result<T> Try(Func<T> func)
    {
        try
        {
            return Success(func());
        }
        catch (Exception ex)
        {
            return Failure(Error.FromException(ex));
        }
    }

    /// <summary>
    /// Tries to execute an async function and wraps the result in a Result&lt;T&gt;.
    /// </summary>
    /// <param name="func">The async function to execute</param>
    /// <returns>Success with the return value if executed without exception, otherwise failure</returns>
    public static async Task<Result<T>> TryAsync(Func<Task<T>> func)
    {
        try
        {
            var result = await func();
            return Success(result);
        }
        catch (Exception ex)
        {
            return Failure(Error.FromException(ex));
        }
    }

    /// <summary>
    /// Converts this result to an exception if it represents a failure, otherwise returns the value.
    /// </summary>
    /// <returns>The value if successful</returns>
    /// <exception cref="InvalidOperationException">Thrown if the result is a failure</exception>
    public T EnsureSuccess()
    {
        if (IsFailure)
            throw new InvalidOperationException($"Result failed: {_error.Message}");
        return _value;
    }

    /// <summary>
    /// Converts a Result&lt;T&gt; to a non-generic Result, discarding the value.
    /// </summary>
    /// <returns>A non-generic result with the same success/failure status</returns>
    public Result ToResult() =>
        _isSuccess ? Result.Success() : Result.Failure(_error);

    #region Equality and Operators

    /// <summary>
    /// Determines whether two Result&lt;T&gt; instances are equal.
    /// </summary>
    public bool Equals(Result<T> other)
    {
        if (_isSuccess != other._isSuccess)
            return false;

        return _isSuccess
            ? EqualityComparer<T>.Default.Equals(_value, other._value)
            : _error.Equals(other._error);
    }

    /// <summary>
    /// Determines whether the specified object is equal to the current Result&lt;T&gt;.
    /// </summary>
    public override bool Equals(object? obj)
    {
        return obj is Result<T> other && Equals(other);
    }

    /// <summary>
    /// Returns a hash code for the current Result&lt;T&gt;.
    /// </summary>
    public override int GetHashCode()
    {
        return _isSuccess
            ? HashCode.Combine(_isSuccess, _value)
            : HashCode.Combine(_isSuccess, _error);
    }

    /// <summary>
    /// Returns a string representation of the Result&lt;T&gt;.
    /// </summary>
    public override string ToString()
    {
        return _isSuccess ? $"Success: {_value}" : $"Failure: {_error}";
    }

    /// <summary>
    /// Equality operator for Result&lt;T&gt; instances.
    /// </summary>
    public static bool operator ==(Result<T> left, Result<T> right) => left.Equals(right);

    /// <summary>
    /// Inequality operator for Result&lt;T&gt; instances.
    /// </summary>
    public static bool operator !=(Result<T> left, Result<T> right) => !left.Equals(right);

    /// <summary>
    /// Implicit conversion from Result&lt;T&gt; to bool (IsSuccess).
    /// </summary>
    public static implicit operator bool(Result<T> result) => result.IsSuccess;

    /// <summary>
    /// Implicit conversion from T to Result&lt;T&gt; (wraps value in Success).
    /// </summary>
    public static implicit operator Result<T>(T value) => Success(value);

    /// <summary>
    /// Implicit conversion from Error to Result&lt;T&gt; (creates Failure).
    /// </summary>
    public static implicit operator Result<T>(Error error) => Failure(error);

    #endregion
}