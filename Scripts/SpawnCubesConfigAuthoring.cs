using Unity.Entities;
using UnityEngine;

namespace _DOTS.Scripts
{
    public class SpawnCubesConfigAuthoring : MonoBehaviour
    {
        public GameObject cubePrefab;
        public int amountToSpawn;

        private class SpawnCubesConfigBaker : Baker<SpawnCubesConfigAuthoring>
        {
            public override void Bake(SpawnCubesConfigAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.None);
                
                AddComponent(entity, new SpawnCubesConfig
                {
                    cubePrefabEntity = GetEntity(authoring.cubePrefab, TransformUsageFlags.Dynamic),
                    amountToSpawn = authoring.amountToSpawn
                });
            }
        }
    }

    public struct SpawnCubesConfig : IComponentData
    {
        public Entity cubePrefabEntity;
        public int amountToSpawn;
    }
}