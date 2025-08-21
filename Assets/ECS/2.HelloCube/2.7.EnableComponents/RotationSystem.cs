
using HelloCube.JobEntity;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine.Assertions;

namespace HelloCube.EnableComponents
{
    
    public partial struct RotationSystem : ISystem
    {
        private float timer;
        const float interval = 1f;
        
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            timer = interval;
            state.RequireForUpdate<Execute.EnableComponents>();
        }
        
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float deltaTime = SystemAPI.Time.DeltaTime;
            timer -= deltaTime;
            if (timer < 0)
            {
                foreach (var rotationSpeedEnable in 
                         SystemAPI.Query<EnabledRefRW<RotationSpeed>>().WithOptions(EntityQueryOptions.IgnoreComponentEnabledState))
                {
                    rotationSpeedEnable.ValueRW = !rotationSpeedEnable.ValueRO;
                }

                timer = interval;
            }
         
            // rotate the cube
            foreach (var (transform,speed) in 
                     SystemAPI.Query<RefRW<LocalTransform>,RefRO<RotationSpeed>>())
            {
                transform.ValueRW = transform.ValueRW.RotateY(speed.ValueRO.RadiansPerSecond * deltaTime);
            }
            
            
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
        }
    }
    

}