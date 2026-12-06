using LineCat.Core;
using LineCat.Core.Entity;
using LineCat.Core.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LineCat.EFCore;

public class DbContextBase : DbContext, LineCat.Core.Entity.IDbContext
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IEntityManager _entityManager;
    private readonly LineCatDbContextOptions _linecatDbOptions;

    public DbContextBase(DbContextOptions options, IServiceProvider serviceProvider) : base(options)
    {
        _serviceProvider = serviceProvider;
        _entityManager = serviceProvider.GetService<IEntityManager>();
        _linecatDbOptions = serviceProvider?.GetLineCatOptions()?.DbContexts?.Values.FirstOrDefault(m => m.DbContextType == GetType());
        Logger = serviceProvider.GetLogger(this);
    }

    protected ILogger Logger { get; }

    /// <summary>
    ///     将在此上下文中所做的所有更改保存到数据库中，同时自动开启事务或使用现有同连接事务
    /// </summary>
    /// <remarks>
    ///     此方法将自动调用 <see cref="M:Microsoft.EntityFrameworkCore.ChangeTracking.ChangeTracker.DetectChanges" /> 
    ///     若要在保存到基础数据库之前发现对实体实例的任何更改，请执行以下操作。这可以通过以下类型禁用
    ///     <see cref="P:Microsoft.EntityFrameworkCore.ChangeTracking.ChangeTracker.AutoDetectChangesEnabled" />.
    /// </remarks>
    /// <returns>
    ///     写入数据库的状态项的数目。
    /// </returns>
    /// <exception cref="T:Microsoft.EntityFrameworkCore.DbUpdateException">
    ///     保存到数据库时遇到错误。
    /// </exception>
    /// <exception cref="T:Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException">
    ///     保存到数据库时会遇到并发冲突。
    ///     当在保存期间影响到意外数量的行时，就会发生并发冲突。
    ///     这通常是因为数据库中的数据在加载到内存后已经被修改。
    /// </exception>
    public override int SaveChanges()
    {
        //IList<AuditEntityEntry> auditEntities = new List<AuditEntityEntry>();
        //if (_linecatDbOptions.AuditEntityEnabled == true)
        //{
        //    IAuditEntityProvider auditEntityProvider = _serviceProvider.GetService<IAuditEntityProvider>();
        //    auditEntities = auditEntityProvider?.GetAuditEntities(this).ToList();
        //}

        //开启或使用现有事务
        BeginOrUseTransaction();

        int count = base.SaveChanges();
        //if (count > 0 && auditEntities?.Count > 0)
        //{
        //    AuditEntityEventData eventData = new AuditEntityEventData(auditEntities);
        //    IEventBus eventBus = _serviceProvider.GetService<IEventBus>();
        //    eventBus?.Publish(this, eventData);
        //}

        return count;
    }

    /// <summary>
    ///     异步地将此上下文中的所有更改保存到数据库中，同时自动开启事务或使用现有同连接事务
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         此方法将自动调用 <see cref="M:Microsoft.EntityFrameworkCore.ChangeTracking.ChangeTracker.DetectChanges" /> 
    ///         若要在保存到基础数据库之前发现对实体实例的任何更改，请执行以下操作。这可以通过以下类型禁用
    ///         <see cref="P:Microsoft.EntityFrameworkCore.ChangeTracking.ChangeTracker.AutoDetectChangesEnabled" />.
    ///     </para>
    ///     <para>
    ///         不支持同一上下文实例上的多个活动操作。请使用“await”确保在此上下文上调用其他方法之前任何异步操作都已完成。
    ///     </para>
    /// </remarks>
    /// <param name="cancellationToken">A <see cref="T:System.Threading.CancellationToken" /> to observe while waiting for the task to complete.</param>
    /// <returns>
    ///     表示异步保存操作的任务。任务结果包含写入数据库的状态条目数。
    /// </returns>
    /// <exception cref="T:Microsoft.EntityFrameworkCore.DbUpdateException">
    ///     保存到数据库时遇到错误。
    /// </exception>
    /// <exception cref="T:Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException">
    ///     保存到数据库时会遇到并发冲突。
    ///     当在保存期间影响到意外数量的行时，就会发生并发冲突。
    ///     这通常是因为数据库中的数据在加载到内存后已经被修改。
    /// </exception>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        //IList<AuditEntityEntry> auditEntities = new List<AuditEntityEntry>();
        //if (_linecatDbOptions.AuditEntityEnabled == true)
        //{
        //    IAuditEntityProvider auditEntityProvider = _serviceProvider.GetService<IAuditEntityProvider>();
        //    auditEntities = auditEntityProvider?.GetAuditEntities(this).ToList();
        //}

        //开启或使用现有事务
        await BeginOrUseTransactionAsync(cancellationToken);

        int count;
        try
        {
            count = await base.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            while (ex.InnerException != null)
            {
                msg += $"---{ex.InnerException.Message}";
                ex = ex.InnerException;
            }
            Logger.LogDebug($"SaveChangesAsync 引发异常：{msg}");
            throw;
        }
        //if (count > 0 && auditEntities?.Count > 0)
        //{
        //    AuditEntityEventData eventData = new AuditEntityEventData(auditEntities);
        //    IEventBus eventBus = _serviceProvider.GetService<IEventBus>();
        //    if (eventBus != null)
        //    {
        //        await eventBus.PublishAsync(this, eventData);
        //    }
        //}

        return count;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Type contextType = GetType();
        IEntityRegister[] registers = _entityManager.GetEntityRegisters(contextType);
        foreach (IEntityRegister register in registers)
        {
            register.RegistTo(modelBuilder);
            //Logger.LogDebug($"将实体类 {register.EntityType} 注册到上下文 {contextType} 中");
        }

        //var types = AppDomain.CurrentDomain.GetAssemblies()
        //            .SelectMany(a => a.GetTypes().Where(t => t.GetInterfaces().Contains(typeof(IEntityMapper))))
        //            .ToArray();
        //foreach (var v in types)
        //{

        //   var i = Activator.CreateInstance(v) as IEntityMapper;
        //    i?.RegistTo(modelBuilder);

        //    //Console.WriteLine(v.FullName);
        //}
    }


    /// <summary>
    /// 开启或使用现有事务
    /// </summary>
    public void BeginOrUseTransaction()
    {
        IUnitOfWork unitOfWork = _serviceProvider.GetService<IUnitOfWork>();
        unitOfWork?.BeginOrUseTransaction(this);
    }
        
    /// <summary>
    /// 异步开启或使用现有事务
    /// </summary>
    public async Task BeginOrUseTransactionAsync(CancellationToken cancellationToken)
    {
        IUnitOfWork unitOfWork = _serviceProvider.GetService<IUnitOfWork>();
        if (unitOfWork != null)
        {
            await unitOfWork.BeginOrUseTransactionAsync(this, cancellationToken);
        }
    }

}
