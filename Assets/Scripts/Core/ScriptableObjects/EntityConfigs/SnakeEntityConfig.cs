using UnityEngine;

namespace Core.ScriptableObjects
{
    [CreateAssetMenu(menuName = "EntityConfig/Snake", fileName = "BaseEntityConfig")]
    public class SnakeEntityConfig : BaseEntityConfig
    {
        [field: SerializeField] public float Speed { private set; get; }
        [field: SerializeField] public string EatText { private set; get; }
        [field: SerializeField] public float EatTextTime { private set; get; }
    }
}