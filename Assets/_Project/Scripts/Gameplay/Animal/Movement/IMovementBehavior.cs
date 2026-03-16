using _Project.Scripts.Gameplay.World;

namespace _Project.Scripts.Gameplay.Animal.Movement
{
    public interface IMovementBehavior
    {
        public IRuntimeMovementBehavior GetRuntime(AnimalController animalController, CameraBoundsService cameraBoundsService);
    }
}
