//--------------------------------------------------------------------------
// File:    SpecificationExtensions.cs
// Content:	Implementation of class SpecificationExtensions
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


using RehaNet.SharedKernel.Specifications;

/// <summary>
/// Extension methods for composing specifications using logical operators.
/// These methods enable building complex specifications from simpler ones.
/// </summary>
public static class SpecificationExtensions
{
    /// <summary>
    /// Combines two specifications using logical AND.
    /// The resulting specification is satisfied only when both input specifications are satisfied.
    /// </summary>
    /// <typeparam name="T">The entity type</typeparam>
    /// <param name="left">The first specification</param>
    /// <param name="right">The second specification</param>
    /// <returns>A new specification representing the logical AND of the inputs</returns>
    /// <remarks>
    /// Example usage:
    /// var activeSpec = new ActiveUsersSpecification();
    /// var recentSpec = new RecentUsersSpecification();
    /// var combinedSpec = activeSpec.And(recentSpec);
    /// 
    /// This will find users who are both active AND recent.
    /// </remarks>
    public static ISpecification<T> And<T>(this ISpecification<T> left, ISpecification<T> right)
    {
        return new AndSpecification<T>(left, right);
    }

    /// <summary>
    /// Combines two specifications using logical OR.
    /// The resulting specification is satisfied when either input specification is satisfied.
    /// </summary>
    /// <typeparam name="T">The entity type</typeparam>
    /// <param name="left">The first specification</param>
    /// <param name="right">The second specification</param>
    /// <returns>A new specification representing the logical OR of the inputs</returns>
    /// <remarks>
    /// Example usage:
    /// var adminSpec = new AdminUsersSpecification();
    /// var moderatorSpec = new ModeratorUsersSpecification();
    /// var privilegedSpec = adminSpec.Or(moderatorSpec);
    /// 
    /// This will find users who are either admins OR moderators.
    /// </remarks>
    public static ISpecification<T> Or<T>(this ISpecification<T> left, ISpecification<T> right)
    {
        return new OrSpecification<T>(left, right);
    }

    /// <summary>
    /// Creates a specification that represents the logical NOT of the input specification.
    /// The resulting specification is satisfied when the input specification is NOT satisfied.
    /// </summary>
    /// <typeparam name="T">The entity type</typeparam>
    /// <param name="specification">The specification to negate</param>
    /// <returns>A new specification representing the logical NOT of the input</returns>
    /// <remarks>
    /// Example usage:
    /// var activeSpec = new ActiveUsersSpecification();
    /// var inactiveSpec = activeSpec.Not();
    /// 
    /// This will find users who are NOT active (i.e., inactive users).
    /// </remarks>
    public static ISpecification<T> Not<T>(this ISpecification<T> specification)
    {
        return new NotSpecification<T>(specification);
    }
}
