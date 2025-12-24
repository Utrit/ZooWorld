using UnityEngine;

namespace Utils
{
    public static class VectorUtils
    {
        public static Vector3 ToFlatVector3(this Vector2 vector)
        {
            return new Vector3(vector.x, 0, vector.y);
        }

        public static Vector3 GetRandomVector(this Vector2 vector)
        {
            return new Vector3(Random.Range(-vector.x, vector.x), 0, Random.Range(-vector.y, vector.y));
        }
    }
}