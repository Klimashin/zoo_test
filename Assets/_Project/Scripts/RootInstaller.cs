using _Project.Scripts.Gameplay.Animal;
using Reflex.Core;
using UnityEngine;

namespace _Project.Scripts
{
    public class RootInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private AnimalsRegistry animalsRegistry;
        
        public void InstallBindings(ContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterValue(animalsRegistry);
        }
    }
}
