using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;

namespace Jobs
{

    /// <summary>
    /// 计算平方
    /// </summary>
    [BurstCompile]
    public struct SquaresJob : IJob
    {
        public NativeArray<int> Nums;

        public void Execute()
        {
            for (int i = 0; i < Nums.Length; i++)
            {
                Nums[i] = Nums[i] * Nums[i];
            }
        }
    }
}
