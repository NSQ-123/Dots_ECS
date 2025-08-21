using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

namespace HelloCube.MainThread
{
    /*state.RequireForUpdate<T>()
    表示当前 System 仅在场景中存在类型为 T 的组件时才会被更新（即执行 OnUpdate 方法）
    如果没有该组件，System 会被跳过（不会报错）
    典型用途：
    控制 System 的开关（例如通过全局配置启用/禁用某些功能）。
    确保 System 只在特定模式下运行（如仅在主线程模式生效）。
    依赖其他模块的初始化（比如需要某个管理器先创建）。*/
    
    // RequireSingletonForUpdate<T> 需要唯一的单例 T 组件
    // HasComponent<T> 检查实体是否有 T 组件（不控制更新）
    partial struct RotationSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            // 声明当前 System 需要依赖 Execute.MainThread 组件才会被激活和执行
            state.RequireForUpdate<Execute.MainThread>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float deltaTime = SystemAPI.Time.DeltaTime;

            foreach (var (transform,speed) in 
                     SystemAPI.Query<RefRW<LocalTransform>, RefRO<RotationSpeed>>())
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
