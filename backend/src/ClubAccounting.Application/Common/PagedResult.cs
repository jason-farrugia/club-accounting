namespace ClubAccounting.Application.Common;

/// <summary>One page of records and the number of all records that match.</summary>
public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount);
