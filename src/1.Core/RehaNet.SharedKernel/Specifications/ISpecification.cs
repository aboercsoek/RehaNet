//--------------------------------------------------------------------------
// File:    ISpecification.cs
// Content:	Definition of interface ISpecification
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

using System.Linq.Expressions;

namespace RehaNet.SharedKernel.Specifications;

/// <summary>
/// Interface for implementing the Specification pattern.
/// Specifications encapsulate complex business rules and query logic in reusable, testable objects.
/// They provide a way to combine and compose business rules in a flexible manner.
/// </summary>
/// <typeparam name="T">The type of entity that this specification applies to</typeparam>
/// <remarks>
/// The Specification pattern serves several important purposes:
/// 
/// 1. **Encapsulation**: Complex business rules are encapsulated in dedicated classes
/// 2. **Reusability**: Specifications can be reused across different queries and contexts
/// 3. **Testability**: Business rules can be unit tested independently
/// 4. **Composability**: Specifications can be combined using AND, OR, NOT operations
/// 5. **Readability**: Code becomes more expressive and business-focused
/// 6. **Maintainability**: Changes to business rules are centralized
/// 
/// Example usage:
/// - var activeUsersSpec = new ActiveUsersSpecification();
/// - var recentUsersSpec = new RecentUsersSpecification(TimeSpan.FromDays(30));
/// - var combinedSpec = activeUsersSpec.And(recentUsersSpec);
/// - var users = await repository.FindAsync(combinedSpec);
/// 
/// Benefits over inline expressions:
/// - Business logic is named and self-documenting
/// - Complex conditions can be broken down into smaller, focused specifications
/// - Specifications can be unit tested
/// - Repository queries become more readable
/// - Business rules can be easily modified without changing repository code
/// </remarks>
public interface ISpecification<T>
{
    /// <summary>
    /// Gets the LINQ expression that represents this specification's criteria.
    /// This expression can be used with Entity Framework or other LINQ providers
    /// to generate efficient database queries.
    /// </summary>
    /// <remarks>
    /// The expression should be designed to work with LINQ providers like Entity Framework.
    /// Avoid complex method calls or operations that cannot be translated to SQL.
    /// 
    /// Examples of good expressions:
    /// - entity => entity.IsActive
    /// - entity => entity.CreatedDate > DateTime.UtcNow.AddDays(-30)
    /// - entity => entity.Name.Contains("search term")
    /// 
    /// Examples to avoid:
    /// - entity => SomeComplexMethod(entity)
    /// - entity => entity.SomeProperty.CustomMethod()
    /// </remarks>
    Expression<Func<T, bool>> Criteria { get; }

    /// <summary>
    /// Gets the list of include expressions for eager loading related entities.
    /// This helps optimize queries by reducing the number of database round trips.
    /// </summary>
    /// <remarks>
    /// Include expressions specify which navigation properties should be loaded
    /// along with the main entity to avoid N+1 query problems.
    /// 
    /// Examples:
    /// - entity => entity.RelatedEntity
    /// - entity => entity.Collection.Select(x => x.NestedProperty)
    /// 
    /// Use sparingly to avoid loading too much data and impacting performance.
    /// </remarks>
    List<Expression<Func<T, object>>> Includes { get; }

    /// <summary>
    /// Gets the list of include expressions for string-based includes.
    /// This is useful for including nested properties using string paths.
    /// </summary>
    /// <remarks>
    /// String includes provide a way to specify deep navigation paths
    /// that might be difficult to express with lambda expressions.
    /// 
    /// Examples:
    /// - "RelatedEntity"
    /// - "RelatedEntity.NestedProperty"
    /// - "Collection.NestedCollection"
    /// 
    /// Use typed includes (Includes property) when possible for better refactoring support.
    /// </remarks>
    List<string> IncludeStrings { get; }

    /// <summary>
    /// Gets the ordering expression for sorting results.
    /// This allows specifications to define their preferred sort order.
    /// </summary>
    /// <remarks>
    /// The ordering expression defines how results should be sorted when this
    /// specification is used. This is optional - if null, no ordering is applied.
    /// 
    /// Example:
    /// query => query.OrderBy(x => x.Name).ThenByDescending(x => x.CreatedDate)
    /// </remarks>
    Expression<Func<IQueryable<T>, IOrderedQueryable<T>>>? OrderBy { get; }

    /// <summary>
    /// Gets the grouping expression for grouping results.
    /// This is useful for specifications that need to aggregate data.
    /// </summary>
    /// <remarks>
    /// Grouping is less commonly used in specifications but can be useful
    /// for analytical queries or when you need to aggregate data.
    /// 
    /// Example:
    /// entity => entity.Category
    /// </remarks>
    Expression<Func<T, object>>? GroupBy { get; }

    /// <summary>
    /// Gets the number of records to take (for limiting results).
    /// When combined with Skip, this enables pagination within specifications.
    /// </summary>
    /// <remarks>
    /// Use Take for:
    /// - Limiting result sets to improve performance
    /// - Implementing "top N" queries
    /// - Pagination (combined with Skip)
    /// 
    /// Set to null for no limit.
    /// </remarks>
    int? Take { get; }

    /// <summary>
    /// Gets the number of records to skip (for pagination).
    /// This works together with Take to implement pagination.
    /// </summary>
    /// <remarks>
    /// Use Skip for:
    /// - Pagination (combined with Take)
    /// - Implementing "offset" queries
    /// 
    /// Set to null for no skip.
    /// </remarks>
    int? Skip { get; }

    /// <summary>
    /// Gets whether paging is enabled for this specification.
    /// When true, Skip and Take values should be respected.
    /// </summary>
    /// <remarks>
    /// This flag helps distinguish between specifications that use Take/Skip
    /// for pagination versus those that use them for limiting results.
    /// </remarks>
    bool IsPagingEnabled { get; }

    /// <summary>
    /// Determines whether the specified entity satisfies this specification.
    /// This method provides in-memory evaluation of the specification criteria.
    /// </summary>
    /// <param name="entity">The entity to evaluate against this specification</param>
    /// <returns>True if the entity satisfies the specification, false otherwise</returns>
    /// <remarks>
    /// This method compiles and executes the Criteria expression against the provided entity.
    /// It's useful for:
    /// - Unit testing specifications
    /// - In-memory filtering of collections
    /// - Validating entities against business rules
    /// 
    /// Note: This method compiles the expression each time it's called.
    /// For performance-critical scenarios with repeated calls, consider caching the compiled expression.
    /// </remarks>
    bool IsSatisfiedBy(T entity);
}


