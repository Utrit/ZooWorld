using Core.Levels;
using UnityEngine;

namespace Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "New Level", menuName = "Level")]
    public class LevelsSO : ScriptableObject
    {
        [field: SerializeField] public Level Level {private set; get;}
    }
}