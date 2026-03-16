using System.Collections.Generic;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Animal
{
    [CreateAssetMenu(fileName = "AnimalDefinition", menuName = "Zoo/Animals/AnimalsRegistry")]
    public class AnimalsRegistry : ScriptableObject
    {
        [SerializeField] private List<AnimalDefinition> AnimalDefinitions;

        public IReadOnlyList<AnimalDefinition> Definitions => AnimalDefinitions;
    }
}
