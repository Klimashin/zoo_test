using _Project.Scripts.Gameplay.Animal.Movement;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Animal
{
    public class AnimalController : MonoBehaviour
    {
        [SerializeField] private Rigidbody rb;

        private AnimalDefinition _definition;
        private bool _isInitialized = false;
        private IRuntimeMovementBehavior _movementBehavior;

        public Vector3 Position => rb.position;

        public void Initialize(AnimalDefinition definition)
        {
            _definition = definition;
            _movementBehavior = _definition.MovementBehavior.GetRuntime(this);
            _isInitialized = true;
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
    }
}
