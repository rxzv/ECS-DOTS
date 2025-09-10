using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace _DOTS.Scripts
{
    public partial class SpawnCubeSystem : SystemBase
    {
        protected override void OnCreate()
        {
            RequireForUpdate<SpawnCubesConfig>();
        }

        protected override void OnUpdate()
        {
            Enabled = false;
            
            SpawnCubesConfig spawnCubesConfig = SystemAPI.GetSingleton<SpawnCubesConfig>();

            for (int i = 0; i < spawnCubesConfig.amountToSpawn; i++)
            {
                Entity spawnedEntity = EntityManager.Instantiate(spawnCubesConfig.cubePrefabEntity);
                SystemAPI.SetComponent(spawnedEntity, LocalTransform.FromPosition(
                    new float3(UnityEngine.Random.Range(-10f, +5f), 0.6f, UnityEngine.Random.Range(-10f, +5f))));
            }
        }
    }
}