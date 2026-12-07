using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Web.Services;

public class TradeDossierApiService(HttpClient httpClient)
    : BaseCrudApiService<TradeDossierDto>(httpClient, "api/tradedossiers");
