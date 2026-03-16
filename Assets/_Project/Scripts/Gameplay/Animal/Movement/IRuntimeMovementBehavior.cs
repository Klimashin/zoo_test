using UnityEngine;

namespace _Project.Scripts.Gameplay.Animal.Movement
{
    public interface IRuntimeMovementBehavior
    {
        public Vector3 GetNextPosition(float fixedDeltaTime);
    }
}
