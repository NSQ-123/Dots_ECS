using Unity.Burst;
using Unity.Entities;
using UnityEngine;

/*是否需要 [BurstCompile]？
1.应该加 [BurstCompile] 的情况：
如果 System 的 逻辑是数值计算密集型（如物理、数学运算、大规模数据处理）。
如果 System 不涉及任何托管对象（如 GameObject、字符串、非 blittable 类型）。
如果 System 需要极致性能优化（Burst 编译后通常快 2-10 倍）。
2.不应该加 [BurstCompile] 的情况：
如果 System 中调用了 非 Burst 兼容的代码（如 Debug.Log、UnityEngine API、C# 反射等）。
如果 System 操作了 托管类型（如 List<T>、string 等非 blittable 类型）。
如果 System 需要 调试复杂逻辑（Burst 代码的调试信息较少）。
3.[BurstCompile] 的粒度是方法级 的，而不是类/结构体级的，
可以在同一个 ISystem 中，部分方法标记 [BurstCompile]，另一部分不标记
4.将 Burst 和非 Burst 逻辑拆分为两个 System
4.1
[BurstCompile] // 整个 System 可 Burst 编译
public partial struct MySystem_Core : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        // 纯数学/ECS 操作
    }
}
4.2
public partial struct MySystem_Debug : ISystem // 非 Burst
{
    public void OnUpdate(ref SystemState state)
    {
        Debug.Log("Debug info");
    }
}

5.查询
简单查询 → SystemAPI.Query
复杂/并行查询 → IJobEntity
动态条件 → EntityQueryBuilder
单例数据 → TryGetSingleton

*/
namespace ESC.MyEneity
{
    public partial struct MyEntitySystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {

        }

        //[BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            foreach (var item in SystemAPI.Query<RefRW<MyEntityData>>())
            {
                Debug.Log($"My Entity Data Position: {item.ValueRW.Position}");
            }
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {

        }
    }
}
