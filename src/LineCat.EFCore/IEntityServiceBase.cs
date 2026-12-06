
using LineCat.Infrastructure.Dtos;

namespace LineCat.EFCore
{
    /// <summary>
    /// 单表增删改查
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TUserKey"></typeparam>
    /// <typeparam name="TSaveDto"></typeparam>
    /// <typeparam name="TQueryDto"></typeparam>
    /// <typeparam name="TRespDto"></typeparam>
    public interface IEntityServiceBase<TEntity, TKey, TUserKey, TSaveDto, TQueryDto, TRespDto>
    {
        IQueryable<TEntity> Entities { get; }

        Task<TEntity> Info(TKey id);

        Task<TRespDto> InfoDto(TKey id);

        Task<PageResult<TRespDto>> GetPage(PageCondition<TQueryDto> pager);

        Task<ApiResult<TRespDto>> Save(TSaveDto dto);

        Task<ApiResult> Delete(TKey[] ids);

        Task<ApiResult> UpdateToDeleted(TKey[] ids);
    }
}
