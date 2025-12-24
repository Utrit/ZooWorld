using UnityEngine;

namespace Core.ScriptableObjects
{
    
    [CreateAssetMenu(menuName = "Config/UiSetting", fileName = "UiCanvasSO")]
    public class UiCanvasSO : ScriptableObject
    {
        [field: SerializeField] public Canvas Canvas { get; private set; }
    }
}