using System;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Animal.Movement
{
    [Serializable]
    public class LinearMovement : IMovementBehavior
    {
        [SerializeField] public float MoveSpeed = 2f;
        [SerializeField] public float DirectionChangeInterval = 1.5f;
        
        public void Tick(AnimalController animalController, float fixedDeltaTime)
        {
            throw new System.NotImplementedException();
        }
    }
}
