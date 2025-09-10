using Unity.Entities;
using Unity.Transforms;

namespace _DOTS.Scripts
{
    [WithAll(typeof(RotatingCube))]
    public readonly partial struct RotatingMovingCubeAspect : IAspect
    {
        public readonly RefRO<Movement> movement;
        public readonly RefRW<LocalTransform> localTransform;
        public readonly RefRO<RotateSpeed> rotateSpeed;

        public void MoveAndRotate(float deltaTime)
        {
            localTransform.ValueRW =
                localTransform.ValueRO.RotateY(rotateSpeed.ValueRO.value * deltaTime);
            localTransform.ValueRW =
                localTransform.ValueRO.Translate(movement.ValueRO.movementVector * deltaTime);
        }
    }
}