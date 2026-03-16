using System;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Animal
{
    public class AnimalCollisionReporter : MonoBehaviour
    {
        public event Action<AnimalController> OnAnimalCollision;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent<AnimalController>(out var otherAnimal))
            {
                return;
            }
            
            OnAnimalCollision?.Invoke(otherAnimal);
        }
    }
}