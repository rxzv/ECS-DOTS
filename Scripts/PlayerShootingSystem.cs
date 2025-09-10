using System;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace _DOTS.Scripts
{
    public partial class PlayerShootingSystem : SystemBase
    {
        public event EventHandler OnShoot; // Для использования неуправляемых элементов
        
        protected override void OnCreate()
        {
            RequireForUpdate<Player>();
        }

        protected override void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.T))
            {
                Entity playerEntity = SystemAPI.GetSingletonEntity<Player>();
                EntityManager.SetComponentEnabled<Stunned>(playerEntity, true);
            }
            
            if (Input.GetKeyDown(KeyCode.Y))
            {
                Entity playerEntity = SystemAPI.GetSingletonEntity<Player>();
                EntityManager.SetComponentEnabled<Stunned>(playerEntity, false);
            }
            
            if (!Input.GetKeyDown(KeyCode.Space))
                return;
            
            SpawnCubesConfig spawnCubesConfig = SystemAPI.GetSingleton<SpawnCubesConfig>();
            
            // EntityCommandBuffer commandBuffer = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);
            EntityCommandBuffer commandBuffer = new EntityCommandBuffer(WorldUpdateAllocator);
            
            foreach ((RefRO<LocalTransform> localTransform, Entity entity) in SystemAPI
                         .Query<RefRO<LocalTransform>>()
                         .WithAll<Player>()
                         .WithDisabled<Stunned>()
                         .WithEntityAccess())
            {
                Entity spawnedEntity = commandBuffer.Instantiate(spawnCubesConfig.cubePrefabEntity);
                commandBuffer.SetComponent(spawnedEntity, new LocalTransform {
                    Position = localTransform.ValueRO.Position,
                    Rotation = quaternion.identity,
                    Scale = 1f
                });
                
                OnShoot?.Invoke(entity, EventArgs.Empty);
                PlayerShootManager.Instance.PlayerShoot(localTransform.ValueRO.Position);
            }
            
            commandBuffer.Playback(EntityManager);
        }
    }
}