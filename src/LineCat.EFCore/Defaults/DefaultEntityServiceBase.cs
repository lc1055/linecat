using LineCat.Core.Entity;
using LineCat.Core.Exceptions;
using LineCat.Core.Identity;
using LineCat.Infrastructure.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LineCat.EFCore.Defaults;

/// <summary>
/// 单表增删改查基类
/// </summary>
/// <typeparam name="TEntity">泛型 实体类</typeparam>
/// <typeparam name="TKey">泛型 实体主键类型</typeparam>
/// <typeparam name="TUserKey">泛型 用户主键类型</typeparam>
/// <typeparam name="TSaveDto">泛型 新增请求类型</typeparam>
/// <typeparam name="TQueryDto">泛型 查询请求类型</typeparam>
/// <typeparam name="TRespDto">泛型 响应数据类型</typeparam>
public abstract class DefaultEntityServiceBase<TEntity, TKey, TUserKey, TSaveDto, TQueryDto, TRespDto> : 
    IEntityServiceBase<TEntity, TKey, TUserKey, TSaveDto, TQueryDto, TRespDto>
    where TEntity : EntityBase<TKey>, IEntity<TKey>, new()
    where TSaveDto: IEntity<TKey>
    where TRespDto : IEntity<TKey>
    where TKey : IEquatable<TKey>
    where TUserKey : IEquatable<TUserKey>
{
    IServiceProvider _serviceProvider;
    IHttpContextAccessor _context;
    protected readonly ICurrentUser<TUserKey> _currentUser;

    public DefaultEntityServiceBase(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _context = serviceProvider.GetService<IHttpContextAccessor>();

        _currentUser = serviceProvider.GetRequiredService<ICurrentUser<TUserKey>>();
    }

    public ICurrentUser<TUserKey> ContextUser
    {
        get
        {
            return _currentUser;
        }
    }


    public IRepository<TEntity, TKey> EntityRepository => _serviceProvider.GetService<IRepository<TEntity, TKey>>();

    public IQueryable<TEntity> Entities
    {
        get { return EntityRepository.QueryAsNoTracking(); }
    }

    /// <summary>
    /// 获取单条数据。子类可重写以附加状态过滤等条件
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public virtual async Task<TEntity> Info(TKey id)
    {
        var en = await Entities.FirstOrDefaultAsync(p => p.Id.Equals(id));
        if (en == null)
        {
            throw new NotFoundException("记录不存在");
        }

        return en;
    }


    /// <summary>
    /// 获取单条数据Dto。子类可重写以转换额外字段
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public virtual async Task<TRespDto> InfoDto(TKey id)
    {
        var en = await Entities.FirstOrDefaultAsync(p => p.Id.Equals(id));
        if (en == null)
        {
            throw new NotFoundException("记录不存在");
        }
        return en.AdaptTo<TRespDto>();
    }

    /// <summary>
    /// 分页。子类可重写以自定义投影或额外的分页结果处理；
    /// 重写时仍需先调用 <see cref="QueryWhere"/> 保留查询条件语义。
    /// </summary>
    /// <param name="pager"></param>
    /// <returns></returns>
    public virtual async Task<PageResult<TRespDto>> GetPage(PageCondition<TQueryDto> pager)
    {
        var query = Entities;
        query = QueryWhere(query, pager);

        //int total = query.Count();
        //int skip = (pager.PageIndex - 1 < 0 ? 0 : pager.PageIndex - 1) * pager.PageSize;
        //var rows = await query.OrderByDescending(p => p.Id).Skip(skip).Take(pager.PageSize).ToListAsync();
        var rows = await query.PageQuery(pager, out int total).ToListAsync();

        var r = new PageResult<TRespDto>
        {
            Total = total,
            Data = rows.AdaptTo<List<TRespDto>>(),
            PageIndex = pager.PageIndex,
            PageSize = pager.PageSize
        };
        return r;
    }

    /// <summary>
    /// 查询分页数据，子类可重写
    /// </summary>
    /// <param name="query"></param>
    /// <param name="pager"></param>
    /// <returns></returns>
    public virtual IQueryable<TEntity> QueryWhere(IQueryable<TEntity> query, PageCondition<TQueryDto> pager)
    {
        return query;
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<ApiResult<TRespDto>> Save(TSaveDto dto)
    {
        var r = new ApiResult<TRespDto>();

        try
        {
            if (dto == null)
            {
                throw new BadRequestException("参数不能为空");
            }

            var before = await BeforeSave(dto);
            if (before.IsError())
            {
                r.Fail(before.msg);
                return r;
            }

            var model = new TEntity();

            if (dto.Id == null || string.IsNullOrWhiteSpace(dto.Id.ToString()) || dto.Id.ToString() == "0")
            {
                //新增
                dto.AdaptTo(model);
                model.Id = CreateNewId();
                if (model is EntityBaseCreator<TKey, TUserKey> m)
                {
                    m.CreatedDate = DateTime.Now;
                    m.CreatedUserId = _currentUser.Id;
                    m.CreatedUserName = _currentUser.UserName;
                }
                await BeforeInsert(model);
                await EntityRepository.InsertAsync(model);
            }
            else
            {
                //保存
                model = await EntityRepository.Query().FirstOrDefaultAsync(p => p.Id.Equals(dto.Id));
                if (model == null)
                {
                    throw new NotFoundException("记录不存在");
                }

                dto.AdaptTo(model);
                if (model is EntityBaseOperator<TKey, TUserKey> m)
                {
                    m.UpdatedDate = DateTime.Now;
                    m.UpdatedUserId = _currentUser.Id;
                    m.UpdatedUserName = _currentUser.UserName;
                }
                await BeforeUpdate(model);
                await EntityRepository.UpdateAsync(model);
            }

            r.Success("", model.AdaptTo<TRespDto>());
        }
        catch (Exception e)
        {
            r.Fail(e.Message);
        }

        return r;
    }

    /// <summary>
    /// 由子类来创建主键id
    /// </summary>
    /// <returns></returns>
    public virtual TKey CreateNewId()
    {
        if (typeof(TKey) == typeof(string))
        {
            object newId = Guid.NewGuid().ToString();
            return (TKey)newId;
        }
        else if (typeof(TKey) == typeof(Guid))
        {
            object newId = Guid.NewGuid();
            return (TKey)newId;
        }
        else
        {
            throw new NotSupportedException($"新建id 不支持类型 {typeof(TKey).Name}. 可在子类中重写 CreateNewId() 方法，来创建自定义的id。");
        }
    }

    /// <summary>
    /// 保存之前的事件
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public virtual Task<ApiResult> BeforeSave(TSaveDto dto)
    {
        var r = new ApiResult();
        r.Success();
        return Task.FromResult(r);
    }
    public virtual Task BeforeInsert(TEntity model)
    {
        return Task.FromResult(0);
    }
    public virtual Task BeforeUpdate(TEntity model)
    {
        return Task.FromResult(0);
    }



    /// <summary>
    /// 物理删除。需要软删除的实体应在子类中重写本方法并转调 <see cref="UpdateToDeleted"/>，
    /// 保证调用方（控制器、其他服务）无需感知删除语义差异。
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    public virtual async Task<ApiResult> Delete(TKey[] ids)
    {
        var r = new ApiResult();
        try
        {
            await EntityRepository.DeleteAsync(m => ids.Contains(m.Id));
            r.Success();
        }
        catch (Exception e)
        {
            r.Fail(e.Message);
        }
        return r;
    }

    /// <summary>
    /// 更新至删除状态（软删除），仅对 <see cref="EntityBaseDeleter{TKey, TUserKey}"/> 实体写入删除人信息。
    /// 子类可重写以追加业务状态（例如回收站标记），重写时建议保留原有删除人字段的赋值逻辑。
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    public virtual async Task<ApiResult> UpdateToDeleted(TKey[] ids)
    {
        var r = new ApiResult();
        try
        {
            if (ids.Length > 0)
            {
                var list = await EntityRepository.Query().Where(m => ids.Contains(m.Id)).ToListAsync();
                foreach (var i in list)
                {
                    if (i is EntityBaseDeleter<TKey, TUserKey> m)
                    {
                        m.DeletedUserId = _currentUser.Id;
                        m.DeletedUserName = _currentUser.UserName;
                        m.DeletedDate = DateTime.Now;
                    }
                }
                await EntityRepository.UpdateAsync(list.ToArray());
            }
            r.Success();
        }
        catch (Exception e)
        {
            r.Fail(e.Message);
        }
        return r;
    }

}
