using _Project.Scripts.Gameplay.World;
using Reflex.Core;
using UnityEngine;

namespace _Project.Scripts.Gameplay
{
    public class GameplayInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private Camera gameplayCamera;
        
        public void InstallBindings(ContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterValue(gameplayCamera);

            var cameraBoundsService = new CameraBoundsService(gameplayCamera);
            cameraBoundsService.Recalculate();
            containerBuilder.RegisterValue(cameraBoundsService);
            containerBuilder.RegisterValue(new AnimalCollisionService());
            containerBuilder.RegisterValue(new ZooStatsService());
        }
    }
}
