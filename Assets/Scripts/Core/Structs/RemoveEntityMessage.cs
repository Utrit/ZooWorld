namespace Core.Structs
{
    public struct RemoveEntityMessage
    {
        public uint EntityId;

        public RemoveEntityMessage(uint entityId)
        {
            EntityId = entityId;
        }
    }
}