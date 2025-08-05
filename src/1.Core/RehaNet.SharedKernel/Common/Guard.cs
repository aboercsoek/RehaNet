//--------------------------------------------------------------------------
// File:    Guard.cs
// Content:	Implementation of class Guard
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Common;

/// <summary>
/// Provides guard clauses to validate method parameters and state conditions.
/// Guard clauses help implement the "fail fast" principle by validating inputs
/// at the beginning of methods and throwing appropriate exceptions when validation fails.
/// </summary>
/// <remarks>
/// The Guard class implements common validation patterns used throughout the RehaNet system:
/// 
/// 1. **Parameter Validation**: Ensures method parameters meet expected criteria
/// 2. **State Validation**: Verifies object state before operations
/// 3. **Business Rule Enforcement**: Validates business constraints
/// 4. **Defensive Programming**: Prevents invalid operations from proceeding
/// 
/// Key Benefits:
/// - Consistent error handling across the application
/// - Clear, readable validation code
/// - Early detection of programming errors
/// - Standardized exception messages
/// - Compile-time parameter name resolution
/// 
/// Usage Patterns:
/// - Use at the beginning of public methods to validate parameters
/// - Use before state-changing operations to ensure valid state
/// - Use in constructors to ensure objects are created in valid state
/// - Use in property setters to maintain invariants
/// 
/// Examples:
/// Guard.Against.Null(user, nameof(user));
/// Guard.Against.NullOrEmpty(email, nameof(email));
/// Guard.Against.InvalidCondition(age >= 0, nameof(age), "Age must be non-negative");
/// </remarks>
public static class Guard
{
    /// <summary>
    /// Provides access to guard clause methods.
    /// This property enables the fluent syntax: Guard.Against.Null(...)
    /// </summary>
    public static GuardClauseExtensions Against { get; } = new();
}

