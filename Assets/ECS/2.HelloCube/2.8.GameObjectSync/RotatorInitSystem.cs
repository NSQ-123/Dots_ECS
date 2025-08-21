
using HelloCube.JobEntity;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.Assertions;

namespace HelloCube.GameObjectSync
{
    
    public partial struct RotatorInitSystem : ISystem
    {
        
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<DirectoryManaged>();
            state.RequireForUpdate<Execute.GameObjectSync>();
        }


        public void OnUpdate(ref SystemState state)
        {
            var directory = SystemAPI.ManagedAPI.GetSingleton<DirectoryManaged>();
            var ecb = new EntityCommandBuffer(Allocator.Temp);

            foreach (var (rotationSpeed,entity) in 
                     SystemAPI.Query<RotationSpeed>().WithNone<RotatorGO>().WithEntityAccess())
            {
                var go = GameObject.Instantiate(directory.RotatorPrefab);
                ecb.AddComponent(entity,new RotatorGO(go));
            }
            ecb.Playback(state.EntityManager);
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
        }
    }

    public class RotatorGO : IComponentData
    {
        public GameObject Value;

        public RotatorGO(GameObject value)
        {
            Value = value;
        }
        public RotatorGO()
        { 
        }
    }


}