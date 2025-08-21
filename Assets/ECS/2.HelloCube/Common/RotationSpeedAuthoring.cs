using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace HelloCube
{
    public class RotationSpeedAuthoring : MonoBehaviour
    {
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
        }
    }
    
    public struct RotationSpeed : IComponentData
    {
        public float RadiansPerSecond; // 每秒所转动的弧度
    }
}