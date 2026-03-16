using _Project.Scripts.Gameplay.Animal;
using UnityEngine;

namespace _Project.Scripts.Gameplay.World
{
    public class AnimalCollisionService
    {
        public void Register(AnimalController animal)
        {
            animal.OtherAnimalCollision += other => HandleCollision(animal, other);
        }

        private void HandleCollision(AnimalController first, AnimalController second)
        {
            if (!first.IsAlive || !second.IsAlive)
            {
                return;
            }

            if (!ShouldProcess(first, second))
            {
                return;
            }

            Resolve(first, second);
        }
        
        private void Resolve(AnimalController a, AnimalController b)
        {
            if (a.Role == AnimalRole.Prey && b.Role == AnimalRole.Prey)
            {
                return;
            }

            if (a.Role == AnimalRole.Predator && b.Role == AnimalRole.Prey)
            {
                KillPrey(predator: a, prey: b);
                return;
            }

            if (a.Role == AnimalRole.Prey && b.Role == AnimalRole.Predator)
            {
                KillPrey(predator: b, prey: a);
                return;
            }

            if (a.Role == AnimalRole.Predator && b.Role == AnimalRole.Predator)
            {
                ResolvePredatorVsPredator(a, b);
            }
        }
        
        private void KillPrey(AnimalController predator, AnimalController prey)
        {
            Debug.Log($"{predator.name} ate {prey.name}");
            prey.Die();
        }
        
        private void ResolvePredatorVsPredator(AnimalController a, AnimalController b)
        {
            AnimalController loser = UnityEngine.Random.value < 0.5f ? a : b;
            AnimalController winner = loser == a ? b : a;

            Debug.Log($"{winner.name} defeated {loser.name}");
            loser.Die();
        }
        
        // @NOTE: to avoid handling collision event between two animals twice we can use InstanceId hack
        private static bool ShouldProcess(AnimalController a, AnimalController b)
        {
            return a.GetInstanceID() < b.GetInstanceID();
        }
    }
}
