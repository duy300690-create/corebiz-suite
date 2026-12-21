using CoreBiz.Erp.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreBiz.Erp.Api.Data.Repositories;

/// <summary>
/// Cài đặt dùng chung cho mọi Entity kế thừa BaseEntity:
/// tự động sinh Key (Guid "N") không trùng khi thêm mới, hỗ trợ tìm kiếm / cập nhật / xóa theo Key.
/// </summary>
public class BaseRepository<TEntity>(ErpDbContext db) : IBaseRepository<TEntity>
    where TEntity : BaseEntity
{
    protected ErpDbContext Db => db;
    protected DbSet<TEntity> Set => db.Set<TEntity>();

    public virtual async Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Set.AsNoTracking().ToListAsync(cancellationToken);
    }

    public virtual async Task<TEntity?> GetByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;
        return await Set.AsNoTracking().FirstOrDefaultAsync(x => x.Key == key, cancellationToken);
    }

    public virtual async Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        entity.EnsureKey();

        // Đảm bảo tuyệt đối không trùng Key trong DB
        while (await Set.AsNoTracking().AnyAsync(x => x.Key == entity.Key, cancellationToken))
        {
            entity.Key = BaseEntity.GenerateNewKey();
        }

        Set.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public virtual async Task<TEntity?> UpdateByKeyAsync(string key, TEntity model, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;

        var existing = await Set.FirstOrDefaultAsync(x => x.Key == key, cancellationToken);
        if (existing is null) return null;

        model.Key = existing.Key;
        db.Entry(existing).CurrentValues.SetValues(model);
        await db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public virtual async Task<TEntity?> UpdateByKeyAsync(string key, Action<TEntity> updateAction, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;

        var existing = await Set.FirstOrDefaultAsync(x => x.Key == key, cancellationToken);
        if (existing is null) return null;

        updateAction(existing);
        await db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public virtual async Task<bool> DeleteByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return false;

        var existing = await Set.FirstOrDefaultAsync(x => x.Key == key, cancellationToken);
        if (existing is null) return false;

        Set.Remove(existing);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
