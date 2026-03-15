using _Project.Scripts.Gameplay.Animal.Movement;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Animal
{
    [CreateAssetMenu(fileName = "AnimalDefinition", menuName = "Zoo/Animals/Animal Definition")]
    public sealed class AnimalDefinition : ScriptableObject
    {
        [SerializeField, Header("Identity")] public string Id;
        [SerializeField] public string DisplayName;
        [SerializeField] public AnimalRole Role;
        [SerializeField] public GameObject Prefab;
        [SerializeReference, SubclassSelector] public IMovementBehavior MovementBehavior;
    }
}
