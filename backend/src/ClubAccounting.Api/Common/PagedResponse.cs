namespace ClubAccounting.Api.Common;

public record PagedResponse<T>(IReadOnlyList<T> Items, int TotalCount);
