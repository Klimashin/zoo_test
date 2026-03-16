using System;
using _Project.Scripts.Gameplay.Animal.Movement;
using _Project.Scripts.Gameplay.World;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Animal
{
    public class AnimalController : MonoBehaviour
    {
        [SerializeField] private Rigidbody rb;
        [SerializeField] private AnimalCollisionReporter collisionReporter;

        private AnimalDefinition _definition;
        private CameraBoundsService _cameraBoundsService;
        private bool _isInitialized;
        private IRuntimeMovementBehavior _movementBehavior;

        public Vector3 Position => rb.position;
        public AnimalRole Role => _definition.Role;
        public bool IsAlive { get; private set; }
        
        public event Action<AnimalController> OtherAnimalCollision;
        public event Action<AnimalController> Died;

        public void Initialize(AnimalDefinition definition, CameraBoundsService cameraBoundsService)
        {
            _definition = definition;
            _cameraBoundsService = cameraBoundsService;
            _movementBehavior = _definition.MovementBehavior.GetRuntime(this, _cameraBoundsService);
            IsAlive = true;
            collisionReporter.OnAnimalCollision += OnOtherAnimalCollision;
            _isInitialized = true;
        }
        
        public void Die()
        {
            if (!IsAlive)
            {
                return;
            }

            IsAlive = false;
            Died?.Invoke(this);
            Destroy(gameObject);
        }

        private void FixedUpdate()
        {
            if (!_isInitialized)
            {
                return;
            }

            var nextPosition = _movementBehavior.GetNextPosition(Time.fixedDeltaTime);
            rb.MovePosition(nextPosition);
        }
        
        private void OnOtherAnimalCollision(AnimalController otherAnimal)
        {
            Debug.Log($"{name} collided with {otherAnimal.name}");
            
            OtherAnimalCollision?.Invoke(otherAnimal);
        }
    }
}
