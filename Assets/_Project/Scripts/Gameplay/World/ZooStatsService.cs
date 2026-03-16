using _Project.Scripts.Gameplay.Animal;

namespace _Project.Scripts.Gameplay.World
{
    public class ZooStatsService
    {
        public int DeadPreyCount { get; private set; }
        public int DeadPredatorCount { get; private set; }

        public void Register(AnimalController animal)
        {
            animal.Died += OnAnimalDied;
        }

        private void OnAnimalDied(AnimalController animal)
        {
            if (animal.Role == AnimalRole.Prey)
            {
                DeadPreyCount++;
            }
            else
            {
                DeadPredatorCount++;
            }
        }
    }
}
