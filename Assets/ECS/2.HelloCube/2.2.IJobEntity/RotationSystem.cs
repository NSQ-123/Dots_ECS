using Unity.Burst;
using Unity.Entities;
using Unity.Jobs;
using Unity.Transforms;

namespace HelloCube.JobEntity
{
    public partial struct RotationSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Execute.IJobEntity>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {

            var job = new RotationJob() { deltaTime = SystemAPI.Time.DeltaTime};
            //将当前 Job 添加到 ECS 全局依赖链，确保它在前置任务完成后执行
           state.Dependency = job.ScheduleParallel(state.Dependency);

        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {

        }
    }
    
    //IJobEntity 和 IJob (IJobParallelFor)都是用于定义（并行）任务的接口
    /*
    IJobEntity 详解：
    ECS ：专为遍历实体和组件优化，自动生成高效查询。
    隐式查询：通过 partial 类和特性（如 [WithAll]）定义筛选条件
    自动并行化：Unity 自动分割实体批次到多线程
    */
    
    // 定义 Job（必须为 partial 类）
    public partial struct RotationJob : IJobEntity
    {
        public float deltaTime;
        public void Execute(ref LocalTransform transform,in RotationSpeed speed)
        {
            transform = transform.RotateY(-speed.RadiansPerSecond * deltaTime);

        }
    }
    
    
}
