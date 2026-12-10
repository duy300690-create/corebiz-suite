using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IFeedDistributionService
{
    Task<FeedDashboardDto> GetDashboardAsync();
    Task<PeriodLockStatusDto> TogglePeriodLockAsync(string actor);

    Task<IReadOnlyList<FeedSkuDto>> GetSkusAsync();
    Task<FeedSkuDto> CreateSkuAsync(FeedSkuDto dto);
    Task<FeedSkuDto?> UpdateSkuAsync(string sku, FeedSkuDto dto);
    Task<bool> DeleteSkuAsync(string sku);

    Task<IReadOnlyList<FeedCustomerDto>> GetCustomersAsync();
    Task<FeedCustomerDto> CreateCustomerAsync(FeedCustomerDto dto);
    Task<FeedCustomerDto?> UpdateCustomerAsync(string customerCode, FeedCustomerDto dto);
    Task<bool> DeleteCustomerAsync(string customerCode);

    Task<IReadOnlyList<FeedWarehouseLotDto>> GetWarehouseLotsAsync();
    Task<FeedWarehouseLotDto> CreateLotAsync(FeedWarehouseLotDto dto);
    Task<FeedWarehouseLotDto?> UpdateLotAsync(string lotCode, FeedWarehouseLotDto dto);
    Task<bool> DeleteLotAsync(string lotCode);
    Task<bool> RepackDamagedBagsAsync(RepackDamagedRequest req);

    Task<IReadOnlyList<FeedSalesOrderDto>> GetOrdersAsync();
    Task<FeedSalesOrderDto> CreateOrderAsync(FeedSalesOrderDto dto);
    Task<FeedSalesOrderDto?> UpdateOrderAsync(string orderCode, FeedSalesOrderDto dto);
    Task<bool> DeleteOrderAsync(string orderCode);
    Task<FeedSalesOrderDto?> ApproveOrderAsync(string orderCode, bool approved, string note);

    Task<IReadOnlyList<CodCollectionDto>> GetCodCollectionsAsync();
    Task<CodCollectionDto> CreateCodAsync(CodCollectionDto dto);
    Task<CodCollectionDto?> UpdateCodAsync(string codCode, CodCollectionDto dto);
    Task<bool> DeleteCodAsync(string codCode);
    Task<CodCollectionDto?> ConfirmCodReceiptAsync(string codCode);

    Task<IReadOnlyList<DispatchTripDto>> GetDispatchTripsAsync();
    Task<DispatchTripDto> CreateDispatchTripAsync(DispatchTripDto dto);
    Task<DispatchTripDto?> UpdateDispatchTripAsync(string tripCode, DispatchTripDto dto);
    Task<bool> DeleteDispatchTripAsync(string tripCode);
    Task<DispatchTripDto?> ConfirmEpodAsync(string tripCode);

    void ResetData();
}
