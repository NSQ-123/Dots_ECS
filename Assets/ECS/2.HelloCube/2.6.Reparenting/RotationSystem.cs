
using HelloCube.JobEntity;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine.Assertions;

namespace HelloCube.Reparenting
{
    public partial struct RotationSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Execute.Reparenting>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float deltaTime = SystemAPI.Time.DeltaTime;

            foreach (var (transform,speed) in SystemAPI.Query<RefRW<LocalTransform>,RefRO<RotationSpeed>>())
            {
                transform.ValueRW = transform.ValueRW.RotateY(speed.ValueRO.RadiansPerSecond * deltaTime);
            }
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
        }
    }
    
    
    
    //IJobChunk 是 Unity ECS 中的一种作业类型，它允许你按"块"(Chunk)处理实体数据。每个块包含多个具有相同组件组合的实体。
    /*
     优点：
    比 IJobEntity 更底层，提供更多控制
    可以访问完整的块数据，适合批量处理
    性能通常比逐实体处理更高
    */
    
    /*
    关键成员：
    ComponentTypeHandle<T>
    用于访问块中的组件数据
    [ReadOnly] 标记表示不会修改该组件
    
    Execute 方法参数：
    ArchetypeChunk chunk: 当前处理的块
    unfilteredChunkIndex: 块的索引
    useEnabledMask 和 chunkEnabledMask: 用于处理启用/禁用组件的掩码
    */
    
    /*
    chunkEntityCount = chunk.Count 的作用是：
    获取当前块中的实体数量
    优化循环性能（避免重复计算）
    确保安全访问数组（防止越界）
    */
    
    /*
    为什么不用 foreach 或 IJobEntity？
    IJobChunk 更底层，适用于需要直接操作块数据的场景（如批量处理）。
    IJobEntity 更高级，会自动处理遍历，但可能在某些情况下不如 IJobChunk 灵活或高效。
    foreach 不能用于 NativeArray，因为它是托管代码概念，而 ECS 作业运行在 Burst 编译的非托管环境中。
    */
    
    [BurstCompile]
    struct RotationJob : IJobChunk
    {
        public ComponentTypeHandle<LocalTransform> LocalTransformTypeHandle;
        [ReadOnly]
        public ComponentTypeHandle<RotationSpeed> RotationSpeedTypeHandle;
        public float DeltaTime;
        
        
        public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
        {
            Assert.IsFalse(useEnabledMask);
            var transforms = chunk.GetNativeArray(ref LocalTransformTypeHandle);
            var rotationSpeeds = chunk.GetNativeArray(ref RotationSpeedTypeHandle);

            for (int i = 0,chunkEntityCount =chunk.Count; i < chunkEntityCount; i++)
            {
                transforms[i] = transforms[i].RotateY(rotationSpeeds[i].RadiansPerSecond * DeltaTime);
            }
            
        }
    }

}