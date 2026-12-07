using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class AccountingApiService(HttpClient httpClient)
    : BaseCrudApiService<AccountingVoucherDto>(httpClient, "api/accounting")
{
    public Task<int> ImportAsync(List<AccountingVoucherDto> items) => ImportItemsAsync(items);
}
