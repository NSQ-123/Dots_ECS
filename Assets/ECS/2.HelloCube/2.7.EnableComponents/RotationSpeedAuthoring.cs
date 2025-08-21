using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace HelloCube.EnableComponents
{
    public class RotationSpeedAuthoring : MonoBehaviour
    {
        public bool StartEnabled;
        public float DegreesPerSecond = 360.0f; // 每秒所转动的角度
    }

    public class RotationSpeedAuthoringBaker : Baker<RotationSpeedAuthoring>
    {
        public override void Bake(RotationSpeedAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new RotationSpeed
            {
                // 角度转化为弧度
                RadiansPerSecond = math.radians(authoring.DegreesPerSecond)
            });
            SetComponentEnabled<RotationSpeed>(entity,authoring.StartEnabled);
        }
    }

    //IEnableableComponent :可以被禁用，在查询的时候会被过滤掉
    /*
     功能：
    允许动态启用/禁用组件而不改变原型（Archetype）
    比添加/移除组件更高效
    保持内存布局不变
    实现方式：
    组件需要实现 IEnableableComponent 接口
    使用 SetComponentEnabled() 方法控制状态
    */
    public struct RotationSpeed : IComponentData,IEnableableComponent
    {
        public float RadiansPerSecond; // 每秒所转动的弧度
    }
}