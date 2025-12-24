using UnityEngine;

namespace Core.Structs
{
    public struct InWorldTextMessage
    {
        public Vector3 Position;
        public string Text;
        public float Time;

        public InWorldTextMessage(Vector3 position, string text, float time)
        {
            Position = position;
            Text = text;
            Time = time;
        }
    }
}