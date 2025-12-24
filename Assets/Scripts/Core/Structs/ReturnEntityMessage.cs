using Core.Model;

namespace Core.Structs
{
    public struct ReturnEntityMessage
    {
        public uint EntityId;
        public IModel Model;

        public ReturnEntityMessage(uint entityId, IModel model)
        {
            EntityId = entityId;
            Model = model;
        }
    }
}