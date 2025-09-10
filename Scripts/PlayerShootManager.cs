using System;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace _DOTS.Scripts
{
    public class PlayerShootManager : MonoBehaviour
    {
        [SerializeField] private GameObject shootPopupPrefab;
        
        public static PlayerShootManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            // Получаем систему в обычный монобех компонент
            PlayerShootingSystem playerShootingSystem =
                World.DefaultGameObjectInjectionWorld.GetExistingSystemManaged<PlayerShootingSystem>();

            playerShootingSystem.OnShoot += PlayerShootingSystem_OnShoot;
        }

        // Для спавна на основе сущности
        private void PlayerShootingSystem_OnShoot(object sender, EventArgs e)
        {
            Entity playerEntity = (Entity)sender;
            LocalTransform localTransform = World.DefaultGameObjectInjectionWorld.EntityManager
                .GetComponentData<LocalTransform>(playerEntity);
            Instantiate(shootPopupPrefab, localTransform.Position, Quaternion.identity);
        }
        
        // Для спавна в системе
        public void PlayerShoot(Vector3 playerPosition)
            => Instantiate(shootPopupPrefab, playerPosition, Quaternion.identity);
    }
}