//--------------------------------------------------------------------------
// File:    PagedResult.cs
// Content:	Implementation of class PagedResult
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Common;

/// <summary>
/// Represents a paginated result set with metadata about the pagination.
/// This class provides all the information needed to build pagination UI components.
/// </summary>
/// <typeparam name="T">The type of items in the result set</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// Gets the items in the current page
    /// </summary>
    public IReadOnlyCollection<T> Items { get; }

    /// <summary>
    /// Gets the current page number (1-based)
    /// </summary>
    public int PageNumber { get; }

    /// <summary>
    /// Gets the number of items per page
    /// </summary>
    public int PageSize { get; }

    /// <summary>
    /// Gets the total number of items across all pages
    /// </summary>
    public int TotalCount { get; }

    /// <summary>
    /// Gets the total number of pages
    /// </summary>
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;

    /// <summary>
    /// Gets whether there is a previous page
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>
    /// Gets whether there is a next page
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>
    /// Gets the number of the first item on the current page
    /// </summary>
    public int FirstItemOnPage => PageSize > 0 ? (PageNumber - 1) * PageSize + 1 : 0;

    /// <summary>
    /// Gets the number of the last item on the current page
    /// </summary>
    public int LastItemOnPage => Math.Min(PageNumber * PageSize, TotalCount);

    /// <summary>
    /// Gets whether this is the first page
    /// </summary>
    public bool IsFirstPage => PageNumber == 1;

    /// <summary>
    /// Gets whether this is the last page
    /// </summary>
    public bool IsLastPage => PageNumber == TotalPages;

    /// <summary>
    /// Initializes a new instance of the PagedResult class
    /// </summary>
    /// <param name="items">The items in the current page</param>
    /// <param name="pageNumber">The current page number (1-based)</param>
    /// <param name="pageSize">The number of items per page</param>
    /// <param name="totalCount">The total number of items across all pages</param>
    public PagedResult(IReadOnlyCollection<T> items, int pageNumber, int pageSize, int totalCount)
    {
        Items = items ?? throw new ArgumentNullException(nameof(items));
        PageNumber = pageNumber > 0 ? pageNumber : 1;
        PageSize = pageSize > 0 ? pageSize : 10;
        TotalCount = totalCount >= 0 ? totalCount : 0;
    }

    /// <summary>
    /// Creates an empty paginated result
    /// </summary>
    /// <param name="pageNumber">The current page number</param>
    /// <param name="pageSize">The number of items per page</param>
    /// <returns>An empty paginated result</returns>
    public static PagedResult<T> Empty(int pageNumber = 1, int pageSize = 10)
    {
        return new PagedResult<T>(Array.Empty<T>(), pageNumber, pageSize, 0);
    }

    /// <summary>
    /// Creates a paginated result from a collection of all items
    /// </summary>
    /// <param name="allItems">All items to paginate</param>
    /// <param name="pageNumber">The current page number (1-based)</param>
    /// <param name="pageSize">The number of items per page</param>
    /// <returns>A paginated result containing the requested page</returns>
    public static PagedResult<T> Create(IEnumerable<T> allItems, int pageNumber, int pageSize)
    {
        var itemsList = allItems?.ToList() ?? new List<T>();
        var totalCount = itemsList.Count;

        var skip = (pageNumber - 1) * pageSize;
        var pageItems = itemsList.Skip(skip).Take(pageSize).ToList();

        return new PagedResult<T>(pageItems, pageNumber, pageSize, totalCount);
    }

    /// <summary>
    /// Maps the items in this paginated result to a different type
    /// </summary>
    /// <typeparam name="TResult">The target type</typeparam>
    /// <param name="mapper">Function to map from T to TResult</param>
    /// <returns>A new paginated result with mapped items</returns>
    public PagedResult<TResult> Map<TResult>(Func<T, TResult> mapper)
    {
        if (mapper == null)
            throw new ArgumentNullException(nameof(mapper));

        var mappedItems = Items.Select(mapper).ToList();
        return new PagedResult<TResult>(mappedItems, PageNumber, PageSize, TotalCount);
    }
}
