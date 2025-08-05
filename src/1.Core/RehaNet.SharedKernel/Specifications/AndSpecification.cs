//--------------------------------------------------------------------------
// File:    AndSpecification.cs
// Content:	Implementation of class AndSpecification
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------
using System.Linq.Expressions;


namespace RehaNet.SharedKernel.Specifications;

/// <summary>
/// Specification that combines two specifications using logical AND.
/// </summary>
/// <typeparam name="T">The entity type</typeparam>
internal class AndSpecification<T> : Specification<T>
{
    private readonly ISpecification<T> _left;
    private readonly ISpecification<T> _right;

    public AndSpecification(ISpecification<T> left, ISpecification<T> right)
    {
        _left = left ?? throw new ArgumentNullException(nameof(left));
        _right = right ?? throw new ArgumentNullException(nameof(right));
    }

    public override Expression<Func<T, bool>> Criteria
    {
        get
        {
            var leftExpression = _left.Criteria;
            var rightExpression = _right.Criteria;

            // Create parameter for the combined expression
            var parameter = Expression.Parameter(typeof(T));

            // Replace parameters in both expressions with the new parameter
            var leftVisitor = new ReplaceExpressionVisitor(leftExpression.Parameters[0], parameter);
            var rightVisitor = new ReplaceExpressionVisitor(rightExpression.Parameters[0], parameter);

            var leftBody = leftVisitor.Visit(leftExpression.Body);
            var rightBody = rightVisitor.Visit(rightExpression.Body);

            // Combine using AND
            var andExpression = Expression.AndAlso(leftBody!, rightBody!);

            return Expression.Lambda<Func<T, bool>>(andExpression, parameter);
        }
    }

    public override List<Expression<Func<T, object>>> Includes
    {
        get
        {
            var includes = new List<Expression<Func<T, object>>>();
            includes.AddRange(_left.Includes);
            includes.AddRange(_right.Includes);
            return includes;
        }
    }

    public override List<string> IncludeStrings
    {
        get
        {
            var includeStrings = new List<string>();
            includeStrings.AddRange(_left.IncludeStrings);
            includeStrings.AddRange(_right.IncludeStrings);
            return includeStrings;
        }
    }
}