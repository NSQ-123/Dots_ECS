using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;

namespace Jobs
{
    /// <summary>
    /// 计算平方
    /// </summary>
    /// 可以将IJobParallelFor 看作是 IJob 的并行版本
    /// 自动将任务分割成多个批次，在多个线程上并行处理数组数据
    /// 适用于数组/集合操作​​：比如批量修改 NativeArray、NativeList 等

    [BurstCompile] 
    public struct SquaresJobParallel : IJobParallelFor
    {
        public NativeArray<int> Nums;

        public void Execute(int index)
        {
            Nums[index] = Nums[index] * Nums[index];
        }
    }
}