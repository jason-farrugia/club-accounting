namespace ClubAccounting.Application.Common;

/// <summary>What a caller asks of a list, as received. <see cref="ListQuery"/> validates it.</summary>
public record ListRequest(string? Page, string? PageSize, string? Search, string? Sort, string? Direction);
