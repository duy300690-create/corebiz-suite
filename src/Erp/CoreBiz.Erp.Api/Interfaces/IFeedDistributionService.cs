using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Interfaces;

public interface IFeedDistributionService
{
    Task<FeedDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<PeriodLockStatusDto> TogglePeriodLockAsync(string actor, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FeedSkuDto>> GetSkusAsync(CancellationToken cancellationToken = default);
    Task<FeedSkuDto> CreateSkuAsync(FeedSkuDto dto, CancellationToken cancellationToken = default);
    Task<FeedSkuDto?> UpdateSkuAsync(string sku, FeedSkuDto dto, CancellationToken cancellationToken = default);
    Task<KetQuaThaoTac> DeleteSkuAsync(string sku, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FeedCustomerDto>> GetCustomersAsync(CancellationToken cancellationToken = default);
    Task<FeedCustomerDto> CreateCustomerAsync(FeedCustomerDto dto, CancellationToken cancellationToken = default);
    Task<FeedCustomerDto?> UpdateCustomerAsync(string customerCode, FeedCustomerDto dto, CancellationToken cancellationToken = default);
    Task<KetQuaThaoTac> DeleteCustomerAsync(string customerCode, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FeedWarehouseLotDto>> GetWarehouseLotsAsync(CancellationToken cancellationToken = default);
    Task<FeedWarehouseLotDto> CreateLotAsync(FeedWarehouseLotDto dto, CancellationToken cancellationToken = default);
    Task<FeedWarehouseLotDto?> UpdateLotAsync(string lotCode, FeedWarehouseLotDto dto, CancellationToken cancellationToken = default);
    Task<KetQuaThaoTac> DeleteLotAsync(string lotCode, CancellationToken cancellationToken = default);
    Task<int> DeleteLotsByPrefixAsync(string lotCodePrefix, CancellationToken cancellationToken = default);
    Task<bool> RepackDamagedBagsAsync(RepackDamagedRequest req, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FeedSalesOrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default);
    Task<FeedSalesOrderDto> CreateOrderAsync(FeedSalesOrderDto dto, CancellationToken cancellationToken = default);
    Task<FeedSalesOrderDto?> UpdateOrderAsync(string orderCode, FeedSalesOrderDto dto, CancellationToken cancellationToken = default);
    Task<KetQuaThaoTac> DeleteOrderAsync(string orderCode, CancellationToken cancellationToken = default);
    Task<FeedSalesOrderDto?> ApproveOrderAsync(string orderCode, bool approved, string note, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CodCollectionDto>> GetCodCollectionsAsync(CancellationToken cancellationToken = default);
    Task<CodCollectionDto> CreateCodAsync(CodCollectionDto dto, CancellationToken cancellationToken = default);
    Task<CodCollectionDto?> UpdateCodAsync(string codCode, CodCollectionDto dto, CancellationToken cancellationToken = default);
    Task<KetQuaThaoTac> DeleteCodAsync(string codCode, CancellationToken cancellationToken = default);
    Task<CodCollectionDto?> ConfirmCodReceiptAsync(string codCode, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DispatchTripDto>> GetDispatchTripsAsync(CancellationToken cancellationToken = default);
    Task<DispatchTripDto> CreateDispatchTripAsync(DispatchTripDto dto, CancellationToken cancellationToken = default);
    Task<DispatchTripDto?> UpdateDispatchTripAsync(string tripCode, DispatchTripDto dto, CancellationToken cancellationToken = default);
    Task<KetQuaThaoTac> DeleteDispatchTripAsync(string tripCode, CancellationToken cancellationToken = default);
    Task<DispatchTripDto?> ConfirmEpodAsync(string tripCode, CancellationToken cancellationToken = default);

    void ResetData();
}
