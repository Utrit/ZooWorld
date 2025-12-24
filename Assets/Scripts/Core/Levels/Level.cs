using UnityEngine;
using Utils;

namespace Core.Levels
{
    public class Level : MonoBehaviour
    {
        [SerializeField] private Vector2 _levelCenter;
        [SerializeField] private Vector2 _levelExtents;
        
        public Vector2 LevelCenter => _levelCenter;
        public Vector2 LevelExtents => _levelExtents;

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireCube(_levelCenter.ToFlatVector3(), _levelExtents.ToFlatVector3() * 2);
        }
    }
}