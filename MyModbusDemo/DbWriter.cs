using System.Collections.Concurrent;

namespace MyModbusDemo
{
    // 后台写库器：调用方只管入队，写库由独立线程做
    // 队列满、或者重试后仍写不进去时丢弃并计数，不把调用方堵在这里
    internal sealed class DbWriter<T>
    {
        private const int MaxRetry = 3;

        private readonly BlockingCollection<T> queue;
        private readonly Action<List<T>> save;
        private readonly int batchSize;
        private readonly Task consumer;

        private int droppedCount;

        // 队列满、或者写库重试后仍失败时被丢掉的条数
        public int DroppedCount
        {
            get { return Interlocked.CompareExchange(ref droppedCount, 0, 0); }
        }

        // 最近一次写库失败的原因，成功后清空
        public string LastError { get; private set; } = "";

        // save 是真正写库的方法；batchSize 传 1 就是逐条写
        public DbWriter(int capacity, int batchSize, Action<List<T>> save)
        {
            this.batchSize = batchSize;
            this.save = save;

            queue = new BlockingCollection<T>(capacity);

            // 这个循环大部分时间在等队列，用独立线程，不占线程池
            consumer = Task.Factory.StartNew(Consume, TaskCreationOptions.LongRunning);
        }

        // 记一条待写库的数据：只入队，不碰数据库
        public void Enqueue(T item)
        {
            if (queue.IsAddingCompleted) return;

            // 队列满说明数据库一直写不进去：宁可丢记录，也不能把调用方堵在这里
            if (!queue.TryAdd(item))
            {
                Interlocked.Increment(ref droppedCount);
            }
        }

        // 程序退出前调用：不再接收新记录，把队列里剩下的写完
        public void Flush()
        {
            queue.CompleteAdding();
            consumer.Wait(5000);
        }

        private void Consume()
        {
            // 队列空时这里会挂起，不占 CPU；CompleteAdding 之后循环自然结束
            foreach (T item in queue.GetConsumingEnumerable())
            {
                List<T> batch = new List<T> { item };

                // 第一条已经等到了，队列里还攒着的顺手取走，凑成一批
                while (batch.Count < batchSize && queue.TryTake(out T? more))
                {
                    batch.Add(more);
                }

                Save(batch);
            }
        }

        private void Save(List<T> batch)
        {
            for (int attempt = 1; attempt <= MaxRetry; attempt++)
            {
                try
                {
                    save(batch);
                    LastError = "";
                    return;
                }
                catch (Exception ex)
                {
                    // 写库失败不能抛回调用方；重试几次还不行就整批丢掉并计数
                    // 外层是 EF 的套话，真正的原因在 InnerException 里
                    LastError = ex.InnerException?.Message ?? ex.Message;

                    if (attempt == MaxRetry)
                    {
                        Interlocked.Add(ref droppedCount, batch.Count);
                        return;
                    }

                    Thread.Sleep(1000);
                }
            }
        }
    }
}
