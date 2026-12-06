using LineCat.Core;
using LineCat.Core.Authorization;
using LineCat.Core.Entity;
using LineCat.Core.Threading;
using LineCat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using Z.EntityFramework.Plus;

namespace LineCat.EFCore;

public class Repository<TEntity, TKey> : IRepository<TEntity, TKey>
    where TEntity : class, IEntity<TKey>, new()
    where TKey : IEquatable<TKey>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IDbContext _dbContext;
    private readonly DbSet<TEntity> _dbSet;
    private readonly ILogger _logger;
    private readonly ICancellationTokenProvider _cancellationTokenProvider;

    public Repository(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _dbContext = serviceProvider.GetDbContext<TEntity, TKey>();
        _dbSet = ((DbContext)_dbContext).Set<TEntity>();
        _logger = serviceProvider.GetLogger<Repository<TEntity, TKey>>();
        _cancellationTokenProvider = serviceProvider.GetRequiredService<ICancellationTokenProvider>();
    }

    /// <summary>
    /// 获取 数据上下文
    /// </summary>
    public IDbContext DbContext => _dbContext;


    
    public IQueryable<TEntity> Query()
    {
        IQueryable<TEntity> query = _dbSet.AsQueryable();
        return query;
    }

    public IQueryable<TEntity> QueryAsNoTracking()
    {
        IQueryable<TEntity> query = _dbSet.AsQueryable().AsNoTracking();
        return query;
    }

    public async Task<int> InsertAsync(params TEntity[] entities)
    {
        Check.NotNull(entities);
        IUnitOfWork unitOfWork = _serviceProvider.GetUnitOfWork(true);
        entities = CheckInsert(entities);
        await _dbSet.AddRangeAsync(entities, _cancellationTokenProvider.Token);
        int count = await _dbContext.SaveChangesAsync(_cancellationTokenProvider.Token); 
        await unitOfWork.CommitAsync(_cancellationTokenProvider.Token);
        return count;
    }

    public async Task<int> DeleteAsync(params TEntity[] entities)
    {
        Check.NotNull(entities);

        IUnitOfWork unitOfWork = _serviceProvider.GetUnitOfWork(true);
        DeleteInternal(entities);
        int count = await _dbContext.SaveChangesAsync(_cancellationTokenProvider.Token);
        await unitOfWork.CommitAsync(_cancellationTokenProvider.Token);
        return count;
    }

    /// <summary>
    /// 异步删除所有符合特定条件的实体
    /// </summary>
    /// <param name="predicate">查询条件谓语表达式</param>
    /// <returns>操作影响的行数</returns>
    public virtual async Task<int> DeleteAsync(Expression<Func<TEntity, bool>> predicate)
    {
        Check.NotNull(predicate);

        IUnitOfWork unitOfWork = _serviceProvider.GetUnitOfWork(true);

        //调用EF.Plus库批量操作的时候，是不调用SaveChanges的，需要手动开启事务
        await ((DbContextBase)_dbContext).BeginOrUseTransactionAsync(_cancellationTokenProvider.Token);
        int count;
        //if (typeof(ISoftDeletable).IsAssignableFrom(typeof(TEntity)))
        //{
        //    // 逻辑删除
        //    TEntity[] entities = _dbSet.Where(predicate).ToArray();
        //    DeleteInternal(entities);
        //    count = await _dbContext.SaveChangesAsync(_cancellationTokenProvider.Token);
        //}
        //else
        {
            // 物理删除
            count = await _dbSet.Where(predicate).DeleteAsync(_cancellationTokenProvider.Token);
        }
            
        await unitOfWork.CommitAsync(_cancellationTokenProvider.Token);
        return count;
    }

    public async Task<int> UpdateAsync(params TEntity[] entities)
    {
        Check.NotNull(entities);

        IUnitOfWork unitOfWork = _serviceProvider.GetUnitOfWork(true);
        entities = CheckUpdate(entities);
        _Update<TEntity, TKey>((DbContext)_dbContext, entities);
        int count = await _dbContext.SaveChangesAsync(_cancellationTokenProvider.Token);
        await unitOfWork.CommitAsync(_cancellationTokenProvider.Token);
        return count;
    }

    void _Update<_TEntity, _TKey>(DbContext context, params _TEntity[] entities)
        where _TEntity : class, IEntity<_TKey>
    {
        DbSet<_TEntity> set = context.Set<_TEntity>();
        foreach (_TEntity entity in entities)
        {
            try
            {
                EntityEntry<_TEntity> entry = context.Entry(entity);
                if (entry.State == EntityState.Detached)
                {
                    set.Attach(entity);
                    entry.State = EntityState.Modified;
                }
            }
            catch (InvalidOperationException)
            {
                _TEntity oldEntity = set.Find(entity.Id);
                context.Entry(oldEntity).CurrentValues.SetValues(entity);
            }
        }
    }

    /// <summary>
    /// 异步更新所有符合特定条件的实体
    /// </summary>
    /// <param name="predicate">查询条件谓语表达式</param>
    /// <param name="updateExpression">实体更新表达式</param>
    /// <returns>操作影响的行数</returns>
    public virtual async Task<int> UpdateAsync(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, TEntity>> updateExpression)
    {
        Check.NotNull(predicate);
        Check.NotNull(updateExpression);

        IUnitOfWork unitOfWork = _serviceProvider.GetUnitOfWork(true);

        //调用EF.Plus库批量操作的时候，是不调用SaveChanges的，需要手动开启事务
        await ((DbContextBase)_dbContext).BeginOrUseTransactionAsync(_cancellationTokenProvider.Token);
        int count = await _dbSet.Where(predicate).UpdateAsync(updateExpression, _cancellationTokenProvider.Token);
            
        await unitOfWork.CommitAsync(_cancellationTokenProvider.Token);
        return count;
    }

    public async Task<bool> CheckExistsAsync(Expression<Func<TEntity, bool>> predicate, TKey id = default)
    {
        Check.NotNull(predicate);

        TKey defaultId = default;
        var entity = await _dbSet.Where(predicate).Select(m => new { m.Id }).FirstOrDefaultAsync(_cancellationTokenProvider.Token);
        bool exists = !typeof(TKey).IsValueType && ReferenceEquals(id, null) || id.Equals(defaultId)
            ? entity != null
            : entity != null && !EntityBase<TKey>.IsKeyEqual(entity.Id, id);
        return exists;
    }


    #region


    private TEntity[] CheckInsert(params TEntity[] entities)
    {
        //for (int i = 0; i < entities.Length; i++)
        //{
        //    TEntity entity = entities[i];
        //    SetEmptyGuidKey(entity);
        //    entities[i] = entity.CheckICreatedTime<TEntity, TKey>();

        //    string userIdTypeName = _principal?.Identity.GetClaimValueFirstOrDefault(OsharpConstants.UserIdTypeName);
        //    if (userIdTypeName == null)
        //    {
        //        continue;
        //    }
        //    entity = entities[i];
        //    if (userIdTypeName == typeof(int).FullName)
        //    {
        //        entities[i] = entity.CheckICreationAudited<TEntity, TKey, int>(_principal);
        //    }
        //    else if (userIdTypeName == typeof(Guid).FullName)
        //    {
        //        entities[i] = entity.CheckICreationAudited<TEntity, TKey, Guid>(_principal);
        //    }
        //    else
        //    {
        //        entities[i] = entity.CheckICreationAudited<TEntity, TKey, long>(_principal);
        //    }
        //}

        return entities;
    }

    /// <summary>
    /// 检查指定操作的数据权限，验证要操作的数据是否符合特定的验证委托
    /// </summary>
    /// <param name="operation">数据权限操作</param>
    /// <param name="entities">要验证的实体对象</param>
    private void CheckDataAuth(DataAuthOperation operation, params TEntity[] entities)
    {
        //if (entities.Length == 0 || _dataAuthService == null)
        //{
        //    return;
        //}
            
        //bool flag = _dataAuthService.CheckDataAuth<TEntity>(operation, entities);
        //if (!flag)
        //{
        //    throw new Exception($"实体 {typeof(TEntity)} 的数据 {entities.ExpandAndToString(m => m.Id.ToString())} 进行 {operation.ToDescription()} 操作时权限不足");
        //}
    }

    private void DeleteInternal(params TEntity[] entities)
    {
        CheckDataAuth(DataAuthOperation.Delete, entities);
        //if (typeof(ISoftDeletable).IsAssignableFrom(typeof(TEntity)))
        //{
        //    // 逻辑删除
        //    foreach (TEntity entity in entities)
        //    {
        //        ISoftDeletable softDeletableEntity = (ISoftDeletable)entity;
        //        softDeletableEntity.DeletedTime = DateTime.Now;
        //    }
        //}
        //else
        {
            // 物理删除
            _dbSet.RemoveRange(entities);
        }
    }


    private TEntity[] CheckUpdate(params TEntity[] entities)
    {
        CheckDataAuth(DataAuthOperation.Update, entities);

        //string userIdTypeName = _principal?.Identity.GetClaimValueFirstOrDefault(OsharpConstants.UserIdTypeName);
        //if (userIdTypeName == null)
        //{
        //    return entities;
        //}
        //for (var i = 0; i < entities.Length; i++)
        //{
        //    TEntity entity = entities[i];
        //    if (userIdTypeName == typeof(int).FullName)
        //    {
        //        entities[i] = entity.CheckIUpdateAudited<TEntity, TKey, int>(_principal);
        //    }
        //    else if (userIdTypeName == typeof(Guid).FullName)
        //    {
        //        entities[i] = entity.CheckIUpdateAudited<TEntity, TKey, Guid>(_principal);
        //    }
        //    else
        //    {
        //        entities[i] = entity.CheckIUpdateAudited<TEntity, TKey, long>(_principal);
        //    }
        //}

        return entities;
    }

    #endregion


}