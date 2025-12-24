using System;
using Core.Interactions;
using Core.ScriptableObjects;

namespace Core.Model
{
    public interface IModel : IVisitor, IAcceptor, IDisposable
    {
        public string EntityTypeId { get; }
        public ITransform Transform { get; }
        public IEntity View { get; }
        public uint Uid { get; }
        public void SetConfig(BaseEntityConfig config);
        public void OnCreate();
        public void OnRent();
        public void OnReturn();
        public void OnTick(float deltaTime);
        public void SetEntityTypeId(string entityTypeId);
    }
}