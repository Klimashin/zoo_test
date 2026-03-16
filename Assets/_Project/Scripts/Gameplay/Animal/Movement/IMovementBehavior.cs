namespace _Project.Scripts.Gameplay.Animal.Movement
{
    public interface IMovementBehavior
    {
        public IRuntimeMovementBehavior GetRuntime(AnimalController animalController);
    }
}
