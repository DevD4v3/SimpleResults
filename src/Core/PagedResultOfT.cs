using System.Collections.Generic;
using System.Linq;

namespace SimpleResults;

/// <summary>
/// Represents the paged result of an operation.
/// </summary>
/// <typeparam name="T">The type of objects to enumerate.</typeparam>
public sealed class PagedResult<T> : ResultBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PagedResult{T}"/> class.
    /// </summary>
    public PagedResult() { }

    /// <summary>
    /// Gets the data of a page.
    /// </summary>
    /// <value>
    /// The data of a page. 
    /// Its default value is never a null value.
    /// </value>
    public IEnumerable<T> Data { get; init; } = Enumerable.Empty<T>();

    /// <summary>
    /// Gets information about the page.
    /// </summary>
    /// <value>
    /// The information about the page.
    /// Its default value is <c>null</c>.
    /// </value>
    public PagedInfo PagedInfo { get; init; }

    /// <summary>
    /// Gets the data of a page if the operation was successful.
    /// </summary>
    /// <param name="value">The data of the page.</param>
    /// <returns>
    /// <see langword="true" /> if the operation was successful; otherwise,
    /// <see langword="false" />.
    /// </returns>
    public bool TryGetValue(out IEnumerable<T> value)
    {
        value = Data;
        return IsSuccess;
    }

    /// <summary>
    /// Converts an instance of type <see cref="Result"/> to <see cref="PagedResult{T}"/>.
    /// </summary>
    /// <param name="result">An instance of type <see cref="Result"/>.</param>
    public static implicit operator PagedResult<T>(Result result)
        => result.ToPagedResult(Enumerable.Empty<T>(), default);
}
