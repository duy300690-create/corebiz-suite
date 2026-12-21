using CoreBiz.Erp.Api.Data.Entities;

namespace CoreBiz.Erp.Api.Data.Repositories;

/// <summary>
/// Interface Repository dùng chung cho mọi Entity kế thừa BaseEntity (tìm kiếm, thêm, sửa, xóa theo Key).
/// </summary>
public interface IBaseRepository<TEntity> where TEntity : BaseEntity
{
    Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TEntity?> GetByKeyAsync(string key, CancellationToken cancellationToken = default);
    Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task<TEntity?> UpdateByKeyAsync(string key, TEntity model, CancellationToken cancellationToken = default);
    Task<TEntity?> UpdateByKeyAsync(string key, Action<TEntity> updateAction, CancellationToken cancellationToken = default);
    Task<bool> DeleteByKeyAsync(string key, CancellationToken cancellationToken = default);
}
