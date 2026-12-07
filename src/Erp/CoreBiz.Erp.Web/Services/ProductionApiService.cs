using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class ProductionApiService(HttpClient httpClient)
    : BaseCrudApiService<ProductionOrderDto>(httpClient, "api/production");
