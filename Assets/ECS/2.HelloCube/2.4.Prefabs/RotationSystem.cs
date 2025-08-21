using HelloCube.JobEntity;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace HelloCube.Prefabs
{
    public partial struct RotationSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Execute.Prefabs>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float deltaTime = SystemAPI.Time.DeltaTime;
            //获取当前系统运行的总时间（自游戏开始以来的秒数)
            double elapsedTime = SystemAPI.Time.ElapsedTime;

            foreach (var (transform, speed) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<RotationSpeed>>())
            {
                transform.ValueRW = transform.ValueRW.RotateY(speed.ValueRO.RadiansPerSecond * deltaTime);
            }

            /*foreach (var movement in SystemAPI.Query<VerticalMovementAspect>())
            {
                movement.Move(elapsedTime); 
            }*/
            
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
        }
    }

    
    /*IAspect 是一个接口，允许你：
    组合多个相关组件：将经常一起使用的组件打包成一个逻辑单元
    提供自定义访问逻辑：可以添加属性和方法来简化组件交互
    优化查询性能：比手动编写 EntityQuery 更高效
*/

    readonly partial struct VerticalMovementAspect : IAspect
    {
        // 1. 声明包含的组件
        private readonly RefRW<LocalTransform> m_Transform;
        private readonly RefRO<RotationSpeed> m_RotationSpeed;

        // 2. 可以添加自定义属性和方法
        public float Speed => m_RotationSpeed.ValueRO.RadiansPerSecond;
        public void Move(double elapsedTime)
        {
            m_Transform.ValueRW.Position.y = (float)math.sin(elapsedTime * Speed);
        }
    }
}