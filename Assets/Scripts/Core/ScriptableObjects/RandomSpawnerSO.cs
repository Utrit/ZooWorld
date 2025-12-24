using UnityEngine;

namespace Core.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Create RandomSpawnerSO", fileName = "RandomSpawnerSO")]
    public class RandomSpawnerSO : ScriptableObject
    {
        [field: SerializeField] public int SpawnTimingMsMin { get; set; }
        [field: SerializeField] public int SpawnTimingMsMax { get; set; }
        [field: SerializeField] public string[] SpawnPool { get; set; }
    }
}