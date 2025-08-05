//--------------------------------------------------------------------------
// File:    Specification.cs
// Content:	Implementation of class Specification
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

using System.Linq.Expressions;

namespace RehaNet.SharedKernel.Specifications;

/// <summary>
/// Abstract base class for implementing specifications.
/// Provides common functionality and default implementations for the ISpecification interface.
/// </summary>
/// <typeparam name="T">The type of entity that this specification applies to</typeparam>
/// <remarks>
/// This base class simplifies the creation of specifications by providing:
/// - Default implementations for optional properties
/// - A compiled version of the criteria for efficient in-memory evaluation
/// - Helper methods for common operations
/// 
/// Derived classes typically only need to implement the Criteria property
/// and optionally override other properties like Includes or OrderBy.
/// </remarks>
public abstract class Specification<T> : ISpecification<T>
{
    private Func<T, bool>? _compiledExpression;

    /// <summary>
    /// Gets the LINQ expression that represents this specification's criteria.
    /// This must be implemented by derived classes.
    /// </summary>
    public abstract Expression<Func<T, bool>> Criteria { get; }

    /// <summary>
    /// Gets the list of include expressions. Defaults to empty list.
    /// Override this property to specify eager loading requirements.
    /// </summary>
    public virtual List<Expression<Func<T, object>>> Includes { get; } = new();

    /// <summary>
    /// Gets the list of string-based includes. Defaults to empty list.
    /// Override this property to specify string-based eager loading requirements.
    /// </summary>
    public virtual List<string> IncludeStrings { get; } = new();

    /// <summary>
    /// Gets the ordering expression. Defaults to null (no ordering).
    /// Override this property to specify default sort order.
    /// </summary>
    public virtual Expression<Func<IQueryable<T>, IOrderedQueryable<T>>>? OrderBy { get; } = null;

    /// <summary>
    /// Gets the grouping expression. Defaults to null (no grouping).
    /// Override this property for specifications that need grouping.
    /// </summary>
    public virtual Expression<Func<T, object>>? GroupBy { get; } = null;

    /// <summary>
    /// Gets the number of records to take. Defaults to null (no limit).
    /// Override this property for specifications that need result limiting.
    /// </summary>
    public virtual int? Take { get; } = null;

    /// <summary>
    /// Gets the number of records to skip. Defaults to null (no skip).
    /// Override this property for specifications that need result skipping.
    /// </summary>
    public virtual int? Skip { get; } = null;

    /// <summary>
    /// Gets whether paging is enabled. Defaults to false.
    /// Override this property for specifications that implement pagination.
    /// </summary>
    public virtual bool IsPagingEnabled { get; } = false;

    /// <summary>
    /// Determines whether the specified entity satisfies this specification.
    /// Uses a compiled version of the criteria expression for better performance.
    /// </summary>
    /// <param name="entity">The entity to evaluate</param>
    /// <returns>True if the entity satisfies the specification</returns>
    public virtual bool IsSatisfiedBy(T entity)
    {
        // Lazy compilation of the expression for better performance
        _compiledExpression ??= Criteria.Compile();
        return _compiledExpression(entity);
    }

    /// <summary>
    /// Adds an include expression to this specification.
    /// This is a fluent method that returns the specification for chaining.
    /// </summary>
    /// <param name="includeExpression">The expression for the property to include</param>
    /// <returns>This specification instance for method chaining</returns>
    protected virtual Specification<T> AddInclude(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
        return this;
    }

    /// <summary>
    /// Adds a string-based include to this specification.
    /// This is a fluent method that returns the specification for chaining.
    /// </summary>
    /// <param name="includeString">The string path for the property to include</param>
    /// <returns>This specification instance for method chaining</returns>
    protected virtual Specification<T> AddInclude(string includeString)
    {
        IncludeStrings.Add(includeString);
        return this;
    }

    /// <summary>
    /// Creates a specification that applies paging to this specification.
    /// </summary>
    /// <param name="skip">Number of items to skip</param>
    /// <param name="take">Number of items to take</param>
    /// <returns>A new specification with paging applied</returns>
    public virtual ISpecification<T> ApplyPaging(int skip, int take)
    {
        return new PagingSpecification<T>(this, skip, take);
    }

    /// <summary>
    /// Creates a specification that applies ordering to this specification.
    /// </summary>
    /// <param name="orderByExpression">The ordering expression</param>
    /// <returns>A new specification with ordering applied</returns>
    public virtual ISpecification<T> ApplyOrdering(Expression<Func<IQueryable<T>, IOrderedQueryable<T>>> orderByExpression)
    {
        return new OrderingSpecification<T>(this, orderByExpression);
    }
}