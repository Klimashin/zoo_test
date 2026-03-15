using Reflex.Core;
using UnityEngine;

namespace _Project.Scripts
{
    public class RootScope : MonoBehaviour, IInstaller
    {
        public void InstallBindings(ContainerBuilder containerBuilder)
        {
            Debug.Log("Root scope installer");
        }
    }
}
