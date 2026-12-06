using LineCat.Core.Entity;
using LineCat.Infrastructure.Dtos;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LineCat.EFCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using LineCat.Web.Mvc.Filters;

namespace LineCat.Web.Mvc;


/// <summary>
///  增删改查基类
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <typeparam name="TKey"></typeparam>
/// <typeparam name="TReqDto"></typeparam>
/// <typeparam name="TRespDto"></typeparam>
public class _CRUDController<TEntity, TKey, TUserKey, TSaveDto, TReqDto, TRespDto> : LineCat.Web.Mvc._MvcController
    where TEntity : EntityBase<TKey>, new()
{
    IEntityServiceBase<TEntity, TKey, TUserKey, TSaveDto, TReqDto, TRespDto> _service;


    public _CRUDController(IServiceProvider service)
    {
        _service = service.GetService<IEntityServiceBase<TEntity, TKey, TUserKey, TSaveDto, TReqDto, TRespDto>>();
    }

    public _CRUDController(IEntityServiceBase<TEntity, TKey, TUserKey, TSaveDto, TReqDto, TRespDto> service)
    {
        _service = service;
    }

    public IEntityServiceBase<TEntity, TKey, TUserKey, TSaveDto, TReqDto, TRespDto> thisService
    {
        get
        {
            return _service;
        }
    }

    /// <summary>
    /// 获取单条数据
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet]
    public virtual async Task<TEntity> Info([FromQuery] TKey id)
    {
        return await _service.Info(id);
    }

    /// <summary>
    /// 获取单条数据Dto
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet]
    public virtual async Task<TRespDto> InfoDto([FromQuery] TKey id)
    {
        return await _service.InfoDto(id);
    }


    /// <summary>
    /// 批量删除数据
    /// </summary>
    /// <param name="ids">要删除的ID数组</param>
    /// <returns></returns>
    [HttpPost]
    [UnitOfWork]
    public virtual async Task<ApiResult> Delete([FromBody] IEnumerable<TKey> ids)
    {
        return await _service.Delete(ids.ToArray());
    }

    /// <summary>
    /// 假删除
    /// </summary>
    /// <param name="ids">要删除的ID数组</param>
    /// <returns></returns>
    [HttpPost]
    [UnitOfWork]
    public virtual async Task<ApiResult> UpdateToDeleted([FromBody] IEnumerable<TKey> ids)
    {
        return await _service.UpdateToDeleted(ids.ToArray());
    }


    /// <summary>
    /// 获取分页数据
    /// </summary>
    /// <param name="pager"></param>
    /// <returns></returns>
    [HttpPost]
    public virtual async Task<PageResult<TRespDto>> GetPage([FromBody] PageCondition<TReqDto> pager)
    {
        return await _service.GetPage(pager);
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost]
    [UnitOfWork]
    public virtual async Task<ApiResult<TRespDto>> Save([FromForm] TSaveDto dto)
    {
        return await _service.Save(dto);
    }


}