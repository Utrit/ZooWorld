using UnityEngine;

namespace Core.Structs
{
    public struct CreateEntityMessage
    {
        public string EntityId;
        public Vector3 Position;

        public CreateEntityMessage(string entityId, Vector3 position)
        {
            EntityId = entityId;
            Position = position;
        }
    }
}