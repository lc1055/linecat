using Microsoft.Extensions.Hosting;
using System.Collections.Concurrent;

namespace LineCat.Web.BackgroundServices
{
    /// <summary>
    /// 队列成员
    /// </summary>
    public interface IQueueMember
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }


    /// <summary>
    /// 后台队列服务基类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class _BackgroundQueueServiceBase<T> : BackgroundService where T : IQueueMember
    {
        private static BlockingCollection<T> _workQueue = null;
        public static bool IsPause = false;

        public _BackgroundQueueServiceBase(int max = 50)
        {
            _workQueue = new BlockingCollection<T>(max);
        }

        /// <summary>
        /// 重写BackgroundService中的核心方法
        /// </summary>
        /// <param name="cancelToken"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken cancelToken)
        {
            var isCanceled = cancelToken.IsCancellationRequested;
            while (!isCanceled)
            {
                if (IsPause)
                {
                    continue;
                }

                var item = await TakeAsync();
                await DoWork(item);
            }
        }

        public override void Dispose()
        {
            base.Dispose();
            _workQueue?.Dispose();
        }

        /// <summary>
        /// 业务核心方法，需要子类实现
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        protected abstract Task DoWork(T item);


        /// <summary>
        /// 取出一个元素。会阻塞线程，但这里是异步方法。
        /// </summary>
        private async ValueTask<T> TakeAsync()
        {
            var t = await Task.Run(() =>
            {
                var item = _workQueue.Take();
                CustomerLog($"取出队列中元素：{item.Id}");
                return item;
            });
            return t;
        }
        /// <summary>
        /// 取出一个元素。不会阻塞当前线程。
        /// </summary>
        /// <param name="state"></param>
        private bool TryTake(out T item)
        {
            var r = false;
            item = default(T);
            try
            {
                r = _workQueue.TryTake(out item);
                if (r)
                {
                    CustomerLog($"取出队列中元素：{item}");
                }
                else
                {
                    CustomerLog($"队列已空，取出失败。");
                }
            }
            catch (Exception e)
            {
                CustomerLog($"取出时发生异常：{e.Message}");
            }
            return r;
        }
        /// <summary>
        /// 取出所有元素
        /// </summary>
        /// <returns></returns>
        public static List<T> TryTakeAll()
        {
            var list = new List<T>();
            var takeSuccess = false;
            do
            {
                takeSuccess = _workQueue.TryTake(out T item);
                if (takeSuccess)
                {
                    list.Add(item);
                }
            }
            while (takeSuccess);

            return list;
        }

        /// <summary>
        /// 添加一个元素。若队列已满，则会阻塞当前线程。因此最好在非主线程中调用此方法。
        /// </summary>
        /// <param name="item"></param>
        public static void Add(T item)
        {
            try
            {
                _workQueue.Add(item);
                ProducerLog($"添加队列元素：{item.Id}");
            }
            catch (Exception e)
            {
                ProducerLog($"添加元素发生异常：{e.Message}");
            }
        }
        /// <summary>
        /// 添加一个元素。即使队列已满，也不会阻塞当前线程，当然元素也没有添加进队列。
        /// </summary>
        /// <param name="item"></param>
        public static bool TryAdd(T item)
        {
            bool success = false;
            try
            {
                success = _workQueue.TryAdd(item);
                if (success)
                {
                    ProducerLog($"添加队列元素：{item.Id}");
                }
                else
                {
                    ProducerLog($"队列已满，入队失败。");
                }
            }
            catch (Exception e)
            {
                ProducerLog($"添加元素发生异常：{e.Message}");
            }

            return success;
        }

        /// <summary>
        /// 切换 运行/暂停
        /// </summary>
        public static void Switch()
        {
            IsPause = !IsPause;
        }

        /// <summary>
        /// 标识当前队列正在重新排序
        /// </summary>
        private static bool IsMoving = false;
        /// <summary>
        /// 移动到队列某个位置
        /// </summary>
        /// <param name="member"></param>
        /// <param name="moveTo">若为top，则移动到队列头部；若为bottom，则移动到队列尾部；默认为空串，直接移出队列</param>
        /// <returns></returns>
        public static bool MoveTo(T member, string moveTo = "")
        {
            //判断存不存在
            var currItem = _workQueue.ToList().FirstOrDefault(p => p.Id == member.Id);
            if (currItem == null)
            {
                throw new Exception("操作的数据不在队列中。");
            }
            if (IsMoving)
            {
                throw new Exception("队列正在调整，请稍后再试。");
            }

            var needSwitch = false;
            if (!IsPause)
            {
                IsPause = true;
                needSwitch = true;
            }
            IsMoving = true;

            #region 调整
            //全部出队
            var list = TryTakeAll();

            if (moveTo == "top")
            {
                //置顶
                _workQueue.Add(currItem);
            }

            //剩余的重新入队
            var others = list.Where(p => p.Id != currItem.Id).ToList();
            foreach (var i in others)
            {
                _workQueue.Add(i);
            }

            if (moveTo == "bottom")
            {
                //置尾
                _workQueue.Add(currItem);
            }
            #endregion

            IsMoving = false;
            if (needSwitch)
            {
                Switch();
            }
            
            return true;
        }



        public static List<T> GetQueueList()
        {
            return _workQueue.ToList();
        }


        #region 调试用日志
        static bool enableLog = false;
        private static void CustomerLog(string msg)
        {
            if (enableLog)
                Console.WriteLine($"[消费者] {msg}");
        }
        private static void ProducerLog(string msg)
        {
            if (enableLog)
                Console.WriteLine($"[生产者] {msg}");
        }
        #endregion

    }
}
