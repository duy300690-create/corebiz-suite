using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class SalesOrderApiService(HttpClient httpClient)
    : BaseCrudApiService<SalesOrderDto>(httpClient, "api/salesorders");
