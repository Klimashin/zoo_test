using System;
using _Project.Scripts.Gameplay.World;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Animal.Movement
{
    [Serializable]
    public class JumpMovement : IMovementBehavior
    {
        [SerializeField] public float JumpDistance = 1.5f;
        [SerializeField] public float JumpCooldown = 1f;
        [SerializeField] public float JumpDuration = 0.2f;

        public IRuntimeMovementBehavior GetRuntime(AnimalController animalController, CameraBoundsService cameraBoundsService)
        {
            return new JumpMovementRuntime(animalController, this, cameraBoundsService);
        }
    }

    public class JumpMovementRuntime : IRuntimeMovementBehavior
    {
        private readonly AnimalController _animalController;
        private readonly JumpMovement _config;
        private readonly CameraBoundsService _cameraBoundService;
        
        private float _cooldownTimer;
        private bool _isJumping;
        private float _jumpTimer;
        private Vector3 _jumpStart;
        private Vector3 _jumpTarget;
        
        public JumpMovementRuntime(AnimalController animalController, JumpMovement config, CameraBoundsService cameraBoundsService)
        {
            _animalController = animalController;
            _config = config;
            _cameraBoundService = cameraBoundsService;
            
            _cooldownTimer = _config.JumpCooldown;
        }
        
        public Vector3 GetNextPosition(float fixedDeltaTime)
        {
            if (_isJumping)
            {
                _jumpTimer += fixedDeltaTime;

                float t = Mathf.Clamp01(_jumpTimer / _config.JumpDuration);
                var nextPosition = Vector3.Lerp(_jumpStart, _jumpTarget, t);

                if (t >= 1f)
                {
                    _isJumping = false;
                    _cooldownTimer = _config.JumpCooldown;
                    return _jumpTarget;
                }

                return nextPosition;
            }

            _cooldownTimer -= fixedDeltaTime;

            if (_cooldownTimer <= 0f)
            {
                StartJump();
            }

            return _animalController.Position;
        }

        private void StartJump()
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

            var direction = new Vector3(dir2D.x, 0f, dir2D.y);

            _jumpStart = _animalController.Position;
            _jumpTarget = _jumpStart + direction * _config.JumpDistance;

            if (!_cameraBoundService.Contains(_jumpTarget))
            {
                var centerDir = _cameraBoundService.CurrentBounds.center - _jumpStart;
                centerDir.y = 0f;

                if (centerDir.sqrMagnitude > 0.0001f)
                {
                    _jumpTarget = _jumpStart + centerDir.normalized * _config.JumpDistance;
                }
            }

            _jumpTimer = 0f;
            _isJumping = true;
        }
    }
}
