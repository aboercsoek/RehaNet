//--------------------------------------------------------------------------
// File:    PagingSpecification.cs
// Content:	Implementation of class PagingSpecification
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

using System.Linq.Expressions;

namespace RehaNet.SharedKernel.Specifications;

/// <summary>
/// Specification wrapper that adds paging functionality to an existing specification.
/// </summary>
/// <typeparam name="T">The entity type</typeparam>
internal class PagingSpecification<T> : Specification<T>
{
    private readonly ISpecification<T> _specification;

    public PagingSpecification(ISpecification<T> specification, int skip, int take)
    {
        _specification = specification ?? throw new ArgumentNullException(nameof(specification));
        Skip = skip >= 0 ? skip : throw new ArgumentException("Skip must be non-negative", nameof(skip));
        Take = take > 0 ? take : throw new ArgumentException("Take must be positive", nameof(take));
    }

    public override Expression<Func<T, bool>> Criteria => _specification.Criteria;
    public override List<Expression<Func<T, object>>> Includes => _specification.Includes;
    public override List<string> IncludeStrings => _specification.IncludeStrings;
    public override Expression<Func<IQueryable<T>, IOrderedQueryable<T>>>? OrderBy => _specification.OrderBy;
    public override Expression<Func<T, object>>? GroupBy => _specification.GroupBy;
    public override int? Skip { get; }
    public override int? Take { get; }
    public override bool IsPagingEnabled => true;
}
