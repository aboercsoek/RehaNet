//--------------------------------------------------------------------------
// File:    ResultFromNullable.cs
// Content:	Implementation of class ResultFromNullable
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Common;

/// <summary>
/// Static helper class for creating Result instances from nullable values.
/// This class provides methods that require additional generic constraints.
/// </summary>
public static class ResultFromNullable
{
    /// <summary>
    /// Creates a result based on a nullable reference type value.
    /// </summary>
    /// <typeparam name="T">The reference type</typeparam>
    /// <param name="value">The nullable value</param>
    /// <param name="error">The error to use if value is null</param>
    /// <returns>Success with value if not null, failure otherwise</returns>
    public static Result<T> Create<T>(T? value, Error error) where T : class =>
        value is not null ? Result<T>.Success(value) : Result<T>.Failure(error);

    /// <summary>
    /// Creates a result based on a nullable reference type value.
    /// </summary>
    /// <typeparam name="T">The reference type</typeparam>
    /// <param name="value">The nullable value</param>
    /// <param name="errorMessage">The error message to use if value is null</param>
    /// <returns>Success with value if not null, failure otherwise</returns>
    public static Result<T> Create<T>(T? value, string errorMessage) where T : class =>
        value is not null ? Result<T>.Success(value) : Result<T>.Failure(errorMessage);

    /// <summary>
    /// Creates a result based on a nullable struct value.
    /// </summary>
    /// <typeparam name="T">The struct type</typeparam>
    /// <param name="value">The nullable struct value</param>
    /// <param name="error">The error to use if value is null</param>
    /// <returns>Success with value if not null, failure otherwise</returns>
    public static Result<T> Create<T>(T? value, Error error) where T : struct =>
        value.HasValue ? Result<T>.Success(value.Value) : Result<T>.Failure(error);

    /// <summary>
    /// Creates a result based on a nullable struct value.
    /// </summary>
    /// <typeparam name="T">The struct type</typeparam>
    /// <param name="value">The nullable struct value</param>
    /// <param name="errorMessage">The error message to use if value is null</param>
    /// <returns>Success with value if not null, failure otherwise</returns>
    public static Result<T> Create<T>(T? value, string errorMessage) where T : struct =>
        value.HasValue ? Result<T>.Success(value.Value) : Result<T>.Failure(errorMessage);
}
