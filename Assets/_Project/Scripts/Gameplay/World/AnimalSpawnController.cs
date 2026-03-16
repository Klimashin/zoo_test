using _Project.Scripts.Gameplay.Animal;
using Reflex.Attributes;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Project.Scripts.Gameplay.World
{
    public class AnimalSpawnController : MonoBehaviour
    {
        [SerializeField] private float spawnCooldown = 1.5f;
        [SerializeField] private Transform spawnRoot;
        
        private AnimalsRegistry _animalsRegistry;
        private CameraBoundsService _cameraBoundsService;
        private AnimalCollisionService _animalCollisionService;
        private ZooStatsService _zooStatsService;

        private float _currentSpawnCooldown;
        
        [Inject]
        private void Inject(
            AnimalsRegistry animalsRegistry,
            CameraBoundsService cameraBoundsService,
            AnimalCollisionService animalCollisionService,
            ZooStatsService zooStatsService
        ) {
            _animalsRegistry = animalsRegistry;
            _cameraBoundsService = cameraBoundsService;
            _animalCollisionService = animalCollisionService;
            _zooStatsService = zooStatsService;
        }

        private void Update()
        {
            _currentSpawnCooldown += Time.deltaTime;
            while (_currentSpawnCooldown >= spawnCooldown)
            {
                _currentSpawnCooldown -= spawnCooldown;
                SpawnAnimal();
            }
        }

        private void SpawnAnimal()
        {
            var animalDefinition = PickAnimal();
            var spawnPos = _cameraBoundsService.GetRandomPointInBounds();
            var newAnimal = Instantiate(animalDefinition.Prefab, spawnRoot);
            newAnimal.transform.position = spawnPos;

            if (newAnimal.TryGetComponent<AnimalController>(out var animalController))
            {
                animalController.Initialize(animalDefinition, _cameraBoundsService);
                _animalCollisionService.Register(animalController);
                _zooStatsService.Register(animalController);
            }
        }

        private AnimalDefinition PickAnimal()
        {
            int index = Random.Range(0, _animalsRegistry.Definitions.Count);
            return _animalsRegistry.Definitions[index];
        }
    }
}
