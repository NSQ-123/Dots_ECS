using Unity.Entities;
using UnityEngine;

namespace HelloCube.Execute
{
    public enum EExecuteType
    {
        MainThread,
        IJob,
        Aspects,
        Prefabs,
        IJobChunk,
        Reparenting,
        EnableComponents,
        GameObjectSync,
    }

    class ExecuteAuthoring : MonoBehaviour
    {


        public EExecuteType ExecuteType = EExecuteType.MainThread;
    }

    class ExecuteAuthoringBaker : Baker<ExecuteAuthoring>
    {
        public override void Bake(ExecuteAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.None);
            switch (authoring.ExecuteType)
            {
                case EExecuteType.MainThread:
                    AddComponent(entity, new MainThread());
                    break;
                case EExecuteType.IJob:
                    AddComponent<IJobEntity>(entity);
                    break;
                case EExecuteType.Aspects:
                    AddComponent<Aspects>(entity);
                    break;
                case EExecuteType.Prefabs:
                    AddComponent<Prefabs>(entity);
                    break;
                case EExecuteType.IJobChunk:
                    AddComponent<IJobChunk>(entity);
                    break;
                case EExecuteType.Reparenting:
                    AddComponent<Reparenting>(entity);
                    break;
                case EExecuteType.EnableComponents:
                    AddComponent<EnableComponents>(entity);
                    break;
                case EExecuteType.GameObjectSync:
                    AddComponent<GameObjectSync>(entity);
                    break;
            }
        }
    }

    public struct MainThread : IComponentData
    {
    }

    public struct IJobEntity : IComponentData
    {
    }

    public struct Aspects : IComponentData
    {
    }

    public struct Prefabs : IComponentData
    {
    }

    public struct IJobChunk : IComponentData
    {
    }

    public struct Reparenting : IComponentData
    {
    }

    public struct EnableComponents : IComponentData
    {
    }

    public struct GameObjectSync : IComponentData
    {
    }
}
