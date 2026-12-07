using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class PayrollApiService(HttpClient httpClient)
    : BaseCrudApiService<PayrollEntryDto>(httpClient, "api/payroll");
