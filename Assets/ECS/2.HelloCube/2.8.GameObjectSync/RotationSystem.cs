
using HelloCube.JobEntity;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine.Assertions;

namespace HelloCube.GameObjectSync
{
    
    public partial struct RotationSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Execute.GameObjectSync>();
        }
        
        public void OnUpdate(ref SystemState state)
        {
            
            var directory = SystemAPI.ManagedAPI.GetSingleton<DirectoryManaged>();
            if (!directory.RotationToggle.isOn) return;
            
            float deltaTime = SystemAPI.Time.DeltaTime;
         
            // rotate the cube
            foreach (var (transform,speed,go) in 
                     SystemAPI.Query<RefRW<LocalTransform>,RefRO<RotationSpeed>,RotatorGO>())
            {
                transform.ValueRW = transform.ValueRW.RotateY(speed.ValueRO.RadiansPerSecond * deltaTime);
                go.Value.transform.rotation = transform.ValueRO.Rotation;
            }
            
            
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
        }
    }
    

}