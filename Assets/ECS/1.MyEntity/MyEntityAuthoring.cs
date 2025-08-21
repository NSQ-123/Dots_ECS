using Unity.Entities;
using UnityEngine;

namespace ESC.MyEneity
{
    class MyEntityAuthoring : MonoBehaviour
    {
        // 存放编辑器可配置的数据，通过 Baker 进行转换
    }

    class MyEntityAuthoringBaker : Baker<MyEntityAuthoring>
    {
        public override void Bake(MyEntityAuthoring authoring)
        {
            // 创建实体
            var entity = GetEntity(TransformUsageFlags.Dynamic);

            // 添加组件
            AddComponent(entity, new MyEntityData
            {
                Position = authoring.transform.position
            });
        }
    }
}