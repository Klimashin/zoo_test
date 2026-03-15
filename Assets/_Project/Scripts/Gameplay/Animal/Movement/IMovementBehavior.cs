namespace _Project.Scripts.Gameplay.Animal.Movement
{
    public interface IMovementBehavior
    {
        public void Tick(AnimalController animalController, float fixedDeltaTime);
    }
}
