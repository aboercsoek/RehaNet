//--------------------------------------------------------------------------
// File:    NotSpecification.cs
// Content:	Implementation of class NotSpecification
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

using System.Linq.Expressions;

namespace RehaNet.SharedKernel.Specifications;

/// <summary>
/// Specification that represents the logical NOT of another specification.
/// </summary>
/// <typeparam name="T">The entity type</typeparam>
internal class NotSpecification<T> : Specification<T>
{
    private readonly ISpecification<T> _specification;

    public NotSpecification(ISpecification<T> specification)
    {
        _specification = specification ?? throw new ArgumentNullException(nameof(specification));
    }

    public override Expression<Func<T, bool>> Criteria
    {
        get
        {
            var expression = _specification.Criteria;
            var parameter = expression.Parameters[0];
            var body = expression.Body;

            // Negate the expression
            var notExpression = Expression.Not(body);

            return Expression.Lambda<Func<T, bool>>(notExpression, parameter);
        }
    }

    public override List<Expression<Func<T, object>>> Includes => _specification.Includes;
    public override List<string> IncludeStrings => _specification.IncludeStrings;
}