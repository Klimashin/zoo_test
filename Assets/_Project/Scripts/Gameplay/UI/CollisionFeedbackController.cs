using _Project.Scripts.Gameplay.World;
using Reflex.Attributes;
using UnityEngine;

namespace _Project.Scripts.Gameplay.UI
{
    public class CollisionFeedbackController : MonoBehaviour
    {
        private AnimalCollisionService _animalCollisionService;
        private FloatingTextService _floatingTextService;
        
        [Inject]
        private void Inject(AnimalCollisionService animalCollisionService, FloatingTextService floatingTextService)
        {
            _animalCollisionService = animalCollisionService;
            _floatingTextService = floatingTextService;
        }

        private void Start()
        {
            _animalCollisionService.CollisionResolved += OnAnimalCollisionResolved;
        }

        private void OnAnimalCollisionResolved(CollisionResolutionResult resolutionResult)
        {
            if (resolutionResult.OutcomeType is CollisionOutcomeType.PredatorAtePrey 
                                             or CollisionOutcomeType.PredatorAtePredator)
            {
                _floatingTextService.ShowTasty(resolutionResult.Winner.Position);
            }
        }

        private void OnDestroy()
        {
            if (_animalCollisionService != null)
            {
                _animalCollisionService.CollisionResolved -= OnAnimalCollisionResolved;
            }
        }
    }
}
