using System;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Animal.Movement
{
    [Serializable]
    public class LinearMovement : IMovementBehavior
    {
        [SerializeField] public float MoveSpeed = 2f;
        [SerializeField] public float DirectionChangeInterval = 1.5f;

        public IRuntimeMovementBehavior GetRuntime(AnimalController animalController)
        {
            return new LinearMovementRuntime(animalController, this);
        }
    }

    public class LinearMovementRuntime : IRuntimeMovementBehavior
    {
        private readonly AnimalController _animalController;
        private readonly LinearMovement _config;
        
        private Vector3 _currentDirection;
        private float _directionChangeTimer;
        
        public LinearMovementRuntime(AnimalController animalController, LinearMovement config)
        {
            _animalController = animalController;
            _config = config;
            
            _currentDirection = GetRandomDirection();
            _directionChangeTimer = _config.DirectionChangeInterval;
        }
        
        public Vector3 GetNextPosition(float fixedDeltaTime)
        {
            _directionChangeTimer -= fixedDeltaTime;

            if (_directionChangeTimer <= 0f)
            {
                _currentDirection = GetRandomDirection();
                _directionChangeTimer = _config.DirectionChangeInterval;
            }

            return _animalController.Position + _currentDirection * (_config.MoveSpeed * fixedDeltaTime);
        }

        private static Vector3 GetRandomDirection()
        {
            var dir2D = UnityEngine.Random.insideUnitCircle;
            if (dir2D.sqrMagnitude < 0.0001f)
            {
                dir2D = Vector2.right;
            }
            else
            {
                dir2D.Normalize();
            }

            return new Vector3(dir2D.x, 0f, dir2D.y);
        }
    }
}
