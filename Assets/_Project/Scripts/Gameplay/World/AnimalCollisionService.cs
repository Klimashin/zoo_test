using System;
using _Project.Scripts.Gameplay.Animal;

namespace _Project.Scripts.Gameplay.World
{
    public enum CollisionOutcomeType
    {
        None = 0,
        PredatorAtePrey = 1,
        PredatorAtePredator = 2
    }

    public readonly struct CollisionResolutionResult
    {
        public AnimalController Winner { get; }
        public AnimalController Loser { get; }
        public CollisionOutcomeType OutcomeType { get; }

        public CollisionResolutionResult(
            AnimalController winner,
            AnimalController loser,
            CollisionOutcomeType outcomeType)
        {
            Winner = winner;
            Loser = loser;
            OutcomeType = outcomeType;
        }
    }
    
    public class AnimalCollisionService
    {
        public event Action<CollisionResolutionResult> CollisionResolved;
        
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
            CollisionResolved?.Invoke(
                new CollisionResolutionResult(predator, prey, CollisionOutcomeType.PredatorAtePrey));
            prey.Die();
        }
        
        private void ResolvePredatorVsPredator(AnimalController a, AnimalController b)
        {
            var loser = UnityEngine.Random.value < 0.5f ? a : b;
            var winner = loser == a ? b : a;
            
            CollisionResolved?.Invoke(
                new CollisionResolutionResult(winner, loser, CollisionOutcomeType.PredatorAtePredator));
            loser.Die();
        }
        
        // @NOTE: to avoid handling collision event between two animals twice we can use InstanceId hack
        private static bool ShouldProcess(AnimalController a, AnimalController b)
        {
            return a.GetInstanceID() < b.GetInstanceID();
        }
    }
}
