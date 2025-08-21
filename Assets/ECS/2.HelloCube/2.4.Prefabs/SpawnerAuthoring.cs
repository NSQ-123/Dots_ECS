using Unity.Entities;
using UnityEngine;

namespace HelloCube.Prefabs
{
    class SpawnerAuthoring : MonoBehaviour
    {
        public GameObject prefab;
    }

    class SpawnerAuthoringBaker : Baker<SpawnerAuthoring>
    {
        public override void Bake(SpawnerAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.None);
            AddComponent(entity,new Spawner()
            {
                Prefab =GetEntity(authoring.prefab,TransformUsageFlags.None)
            });
        }
    }

    //标记某个实体为"生成器"，并存储其要生成的预制体（Prefab）的 Entity 引用
    struct Spawner : IComponentData
    {
        public Entity Prefab;
    }
    
}
