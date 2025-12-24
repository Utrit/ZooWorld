using UnityEngine;

namespace Core.ScriptableObjects
{
    
    [CreateAssetMenu(menuName = "Config/TextConfig", fileName = "InWorldTextConfig")]
    public class InWorldTextConfigSO : ScriptableObject
    {
        [field: SerializeField] public GameObject TextPrefab { private set; get; }
    }
}