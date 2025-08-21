using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

namespace HelloCube.Reparenting
{
    /// <summary>
    /// 重复父级和反父级
    /// </summary>
    partial struct ReparentingSystem : ISystem
    {
        private bool attached;
        private float timer;
        private const float interval = 1f;
        
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            timer = interval;
            attached = true;
            state.RequireForUpdate<Execute.Reparenting>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            timer -= SystemAPI.Time.DeltaTime;
            if (timer > 0)
            {
                return;
            }
            timer = interval;
            //父级是唯一拥有RotationSpeed的实体，所以我们可以使用GetSingletonEntity
            //由于RotationSpeed 实现了IEnableableComponent 不能简单的使用所以我们可以使用GetSingletonEntity了
            //var rotatorEntity = SystemAPI.GetSingletonEntity<RotationSpeed>();

            var query = SystemAPI.QueryBuilder().WithAll<RotationSpeed>()
                .WithOptions(EntityQueryOptions.IgnoreComponentEnabledState).Build();
            var rotatorEntity = query.GetSingletonEntity();
            
            var ecb = new EntityCommandBuffer(Allocator.Temp);
            if (attached)
            {
                DynamicBuffer<Child> children = SystemAPI.GetBuffer<Child>(rotatorEntity);
                for (var i = 0; i < children.Length; i++)
                {
                    ecb.RemoveComponent<Parent>(children[i].Value);
                }
            }
            else
            {
                //查询所有拥有[局部变换组件]但是没有[旋转组件的实体]
                //WithEntityAccess() 是一个 EntityQuery 方法，它允许在查询结果中包含实体 ID（Entity）
                foreach (var (transform,entity) in 
                         SystemAPI.Query<RefRO<LocalTransform>>().WithNone<RotationSpeed>().WithEntityAccess())
                {
                    ecb.AddComponent(entity,new Parent(){Value = rotatorEntity});
                }
            } 
            ecb.Playback(state.EntityManager);
            attached = !attached;

        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {

        }
    }
}
