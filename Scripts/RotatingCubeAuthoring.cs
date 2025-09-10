using Unity.Entities;
using UnityEngine;

namespace _DOTS.Scripts
{
    public class RotatingCubeAuthoring : MonoBehaviour
    {
        public class RotatingCubeBaker : Baker<RotatingCubeAuthoring>
        {
            public override void Bake(RotatingCubeAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);
                
                AddComponent(entity, new RotatingCube());
            }
        }
    }

    public struct RotatingCube : IComponentData
    {
        
    }
}