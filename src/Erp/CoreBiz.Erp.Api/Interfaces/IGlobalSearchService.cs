using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IGlobalSearchService
{
    Task<IReadOnlyList<GlobalCodeSearchResultDto>> SearchByCodeAsync(string keyword, CancellationToken cancellationToken = default);
}

