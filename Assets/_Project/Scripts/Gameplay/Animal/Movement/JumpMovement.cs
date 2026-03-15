using System;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Animal.Movement
{
    [Serializable]
    public class JumpMovement : IMovementBehavior
    {
        [SerializeField] public float JumpDistance = 1.5f;
        [SerializeField] public float JumpCooldown = 1f;
        [SerializeField] public float JumpDuration = 0.2f;

        public void Tick(AnimalController animalController, float fixedDeltaTime)
        {
            throw new System.NotImplementedException();
        }
    }
}
