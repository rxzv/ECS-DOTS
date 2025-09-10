using Unity.Entities;
using UnityEngine;

public struct RotateSpeed : IComponentData
{
    public int value;
}

public class RotateSpeedAuthoring : MonoBehaviour
{
    public int value;
    
    private class RotateSpeedBaker : Baker<RotateSpeedAuthoring>
    {
        public override void Bake(RotateSpeedAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new RotateSpeed()
            {
                value = authoring.value
            });
        }
    }
}

// Для управляемых типов --------
// public partial class RotatingCubeSystem : SystemBase
// {
//     protected override void OnUpdate()
//     {
//         throw new System.NotImplementedException();
//     }
// }

// Для неуправляемых типов ---------