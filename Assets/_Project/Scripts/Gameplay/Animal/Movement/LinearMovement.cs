using System;
using _Project.Scripts.Gameplay.World;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Animal.Movement
{
    [Serializable]
    public class LinearMovement : IMovementBehavior
    {
        [SerializeField] public float MoveSpeed = 2f;
        [SerializeField] public float DirectionChangeInterval = 1.5f;

        public IRuntimeMovementBehavior GetRuntime(AnimalController animalController, CameraBoundsService cameraBoundsService)
        {
            return new LinearMovementRuntime(animalController, this, cameraBoundsService);
        }
    }

    public class LinearMovementRuntime : IRuntimeMovementBehavior
    {
        private readonly AnimalController _animalController;
        private readonly LinearMovement _config;
        private readonly CameraBoundsService _cameraBoundService;
        
        private Vector3 _currentDirection;
        private float _directionChangeTimer;
        
        public LinearMovementRuntime(AnimalController animalController, LinearMovement config, CameraBoundsService cameraBoundsService)
        {
            _animalController = animalController;
            _cameraBoundService = cameraBoundsService;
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

            var nextPosition = _animalController.Position + _currentDirection * (_config.MoveSpeed * fixedDeltaTime);

            if (!_cameraBoundService.Contains(nextPosition))
            {
                RedirectTowardsCenter();
                nextPosition = _animalController.Position + _currentDirection * (_config.MoveSpeed * fixedDeltaTime);
            }

            return nextPosition;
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
        
        private void RedirectTowardsCenter()
        {
            var bounds = _cameraBoundService.CurrentBounds;
            var center = bounds.center;

            var dir = (center - _animalController.Position);
            dir.y = 0f;

            if (dir.sqrMagnitude > 0.0001f)
            {
                _currentDirection = dir.normalized;
            }
        }
    }
}
