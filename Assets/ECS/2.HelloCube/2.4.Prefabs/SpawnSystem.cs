using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace HelloCube.Prefabs
{
    public partial struct SpawnSystem : ISystem
    {
        private uint updateCounter;
        
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Execute.Prefabs>();
            state.RequireForUpdate<Spawner>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            //创建了一个实体查询（旋转的Cube查询），用于查找 所有包含 RotationSpeed 组件的实体
            //相当于=> var query = state.EntityManager.CreateEntityQuery(ComponentType.ReadOnly<RotationSpeed>());
            var spinningCubesQuery = SystemAPI.QueryBuilder().WithAll<RotationSpeed>().Build();
            if (spinningCubesQuery.IsEmpty)
            {
                var prefab = SystemAPI.GetSingleton<Spawner>().Prefab;
                var instances = state.EntityManager.Instantiate(prefab, 500, Allocator.Temp);
                var random = Random.CreateFromIndex(updateCounter++);

                foreach (var entity in instances)
                {
                    var transform = SystemAPI.GetComponentRW<LocalTransform>(entity);
                    transform.ValueRW.Position = (random.NextFloat3() - new float3(0.5f, 0f, 0.5f)) * 20;
                    
                    // 为新生成的实体添加下落和销毁组件
                    state.EntityManager.AddComponentData(entity, new Falling 
                    { 
                        Speed = random.NextFloat(1f, 5f) 
                    });
                    
                    state.EntityManager.AddComponentData(entity, new DestroyBelowY 
                    { 
                        Threshold = -10f 
                    });
                }
                
            }

        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
        }
    }
}