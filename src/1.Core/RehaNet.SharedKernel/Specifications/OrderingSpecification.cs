//--------------------------------------------------------------------------
// File:    OrderingSpecification.cs
// Content:	Implementation of class OrderingSpecification
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

using System.Linq.Expressions;

namespace RehaNet.SharedKernel.Specifications;

/// <summary>
/// Specification wrapper that adds ordering functionality to an existing specification.
/// </summary>
/// <typeparam name="T">The entity type</typeparam>
internal class OrderingSpecification<T> : Specification<T>
{
    private readonly ISpecification<T> _specification;

    public OrderingSpecification(ISpecification<T> specification, Expression<Func<IQueryable<T>, IOrderedQueryable<T>>> orderBy)
    {
        _specification = specification ?? throw new ArgumentNullException(nameof(specification));
        OrderBy = orderBy ?? throw new ArgumentNullException(nameof(orderBy));
    }

    public override Expression<Func<T, bool>> Criteria => _specification.Criteria;
    public override List<Expression<Func<T, object>>> Includes => _specification.Includes;
    public override List<string> IncludeStrings => _specification.IncludeStrings;
    public override Expression<Func<IQueryable<T>, IOrderedQueryable<T>>>? OrderBy { get; }
    public override Expression<Func<T, object>>? GroupBy => _specification.GroupBy;
    public override int? Skip => _specification.Skip;
    public override int? Take => _specification.Take;
    public override bool IsPagingEnabled => _specification.IsPagingEnabled;
}

