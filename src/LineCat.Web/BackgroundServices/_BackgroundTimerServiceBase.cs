using Microsoft.Extensions.Hosting;

namespace LineCat.Web.BackgroundServices
{
    /// <summary>
    /// 后台定时服务基类
    /// </summary>
    public abstract class _BackgroundTimerServiceBase : BackgroundService 
    {
        private int _timeSpan = 10;

        /// <summary>
        /// 后台定时服务基类
        /// </summary>
        /// <param name="timeSpan">时间间隔，单位秒。默认10秒间隔。</param>
        public _BackgroundTimerServiceBase(int timeSpan = 0)
        {
            if (timeSpan > 0)
            {
                _timeSpan = timeSpan;
            }
        }

        /// <summary>
        /// 重写BackgroundService中的核心方法
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            //使用Task.Delay方式，间隔执行
            while (!stoppingToken.IsCancellationRequested)
            {
                await DoWork(0);
                await Task.Delay(1000 * _timeSpan);
            }
            await Task.CompletedTask;
        }

        public override void Dispose()
        {
            base.Dispose();
        }

        /// <summary>
        /// 业务核心方法，需要子类实现
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        protected abstract Task DoWork(object state);

    }

}
