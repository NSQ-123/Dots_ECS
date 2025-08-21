using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

namespace HelloCube.Prefabs
{
    partial struct FallAndDestroySystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Execute.Prefabs>();
            //state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float deltaTime = SystemAPI.Time.DeltaTime;
            // 使用 EntityCommandBufferSystem 的 ECB, ECB 系统会自动处理 Playback 和 Dispose的调用
            var ecbSingleton = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>();
            var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged);

            var job = new FallAndDestroyJob() { DeltaTime = deltaTime, ECB = ecb.AsParallelWriter() };
            state.Dependency = job.ScheduleParallel(state.Dependency);
            
            // ecb.Playback(state.EntityManager);
            // ecb.Dispose();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
        }
    }


    // 下落组件
    public struct Falling : IComponentData
    {
        public float Speed;
    }

    // 销毁标记组件
    public struct DestroyBelowY : IComponentData
    {
        public float Threshold;
    }

    // 销毁请求组件（用于延迟销毁）
    public struct DestroyTag : IComponentData, IEnableableComponent
    {
    }
    
    
    [BurstCompile]
    public partial struct FallAndDestroyJob : IJobEntity
    {
        public float DeltaTime;
        public EntityCommandBuffer.ParallelWriter ECB;
    
        public void Execute(Entity entity, ref LocalTransform transform, 
            in Falling falling, in DestroyBelowY destroyBelow)
        {
            transform.Position.y -= falling.Speed * DeltaTime;
            if(transform.Position.y < destroyBelow.Threshold)
            {
                ECB.DestroyEntity(entity.Index, entity);
            }
        }
    }
    
}