using LineCat.Core;
using LineCat.EFCore.Defaults;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace LineCat.EFCore;

public class EntityManager : IEntityManager
{
    private readonly ConcurrentDictionary<Type, IEntityRegister[]> _entityRegistersDict = new ConcurrentDictionary<Type, IEntityRegister[]>();
    private readonly ILogger _logger;
    private bool _initialized;

    /// <summary>
    /// 初始化一个<see cref="EntityManager"/>类型的新实例
    /// </summary>
    public EntityManager(IServiceProvider provider)
    {
        _logger = provider.GetLogger<EntityManager>();
    }

    public Type GetDbContextTypeForEntity(Type entityType)
    {
        if (!_initialized)
        {
            throw new Exception("数据访问模块未初始化，请确认数据上下文配置节点 LineCat:DbContexts 与要使用的数据库类型是否匹配");
        }
        var dict = _entityRegistersDict;
        if (dict.IsEmpty)
        {
            throw new Exception("未发现任何数据上下文实体映射配置，请通过对各个实体继承基类“EntityTypeConfigurationBase<TEntity, TKey>”以使实体加载到上下文中");
        }

        foreach (var item in _entityRegistersDict)
        {
            if (item.Value.Any(m => m.EntityType == entityType))
            {
                _logger.LogDebug($"由实体类 {entityType} 获取到所属上下文类型：{item.Key}");
                return item.Key;
            }
        }

        throw new Exception($"无法获取实体类 {entityType} 的所属上下文类型，请通过继承基类“EntityTypeConfigurationBase<TEntity, TKey>”配置实体加载到上下文中");
    }

    public IEntityRegister[] GetEntityRegisters(Type dbContextType)
    {
        if (!_initialized)
        {
            throw new Exception("数据访问模块未初始化，请确认数据上下文配置节点 LineCat:DbContexts 与要使用的数据库类型是否匹配");
        }
        return _entityRegistersDict.ContainsKey(dbContextType) ? _entityRegistersDict[dbContextType] : Array.Empty<IEntityRegister>();
    }

    /// <summary>
    /// 将entity和dbcontext的关系保存起来
    /// </summary>
    public void Initialize()
    {
        var dict = _entityRegistersDict;
        Type[] types = AssemblyManager.FindTypesByBase<IEntityRegister>();
        if (types.Length == 0 || _initialized)
        {
            _logger.LogDebug("数据库上下文实体已初始化，跳过");
            return;
        }

        //创建实体映射类的实例
        List<IEntityRegister> registers = types.Select(type => Activator.CreateInstance(type) as IEntityRegister).ToList();
        List<IGrouping<Type, IEntityRegister>> groups = registers.GroupBy(m => m.DbContextType).ToList();
        Type key;
        dict.Clear();
        foreach (IGrouping<Type, IEntityRegister> group in groups)
        {
            key = group.Key ?? typeof(DefaultDbContext);
            List<IEntityRegister> list = dict.ContainsKey(key) ? dict[key].ToList() : new List<IEntityRegister>();
            list.AddRange(group);
            dict[key] = list.ToArray();
        }

        //添加框架的一些默认实体的实体映射信息（如果不存在）
        //key = typeof(DefaultDbContext);
        //if (dict.ContainsKey(key))
        //{
        //    List<IEntityMapper> list = dict[key].ToList();
        //    list.AddIfNotExist(new EntityInfoConfiguration(), m => m.EntityType.IsBaseOn<IEntityInfo>());
        //    list.AddIfNotExist(new FunctionConfiguration(), m => m.EntityType.IsBaseOn<IFunction>());
        //    list.AddIfNotExist(new KeyValueConfiguration(), m => m.EntityType.IsBaseOn<IKeyValue>());
        //    dict[key] = list.ToArray();
        //}

        foreach (KeyValuePair<Type, IEntityRegister[]> item in dict)
        {
            foreach (IEntityRegister register in item.Value)
            {
                _logger.LogDebug($"数据上下文 {item.Key} 添加实体类型 {register.EntityType} ");
            }
            _logger.LogInformation($"数据上下文 {item.Key} 共添加了 {item.Value.Length} 个实体");
        }

        _initialized = true;
    }
}
