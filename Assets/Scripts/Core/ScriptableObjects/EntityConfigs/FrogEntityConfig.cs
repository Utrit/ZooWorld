using UnityEngine;

namespace Core.ScriptableObjects
{
    [CreateAssetMenu(menuName = "EntityConfig/Frog", fileName = "FrogEntityConfig")]
    public class FrogEntityConfig : BaseEntityConfig
    {
        [field: SerializeField] public float JumpDelayS { private set; get; }
        [field: SerializeField] public float JumpHeight { private set; get; }
        [field: SerializeField] public float JumpDistance { private set; get; }
    }
}