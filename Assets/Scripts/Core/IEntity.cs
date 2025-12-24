using System;
using Core.Model;

namespace Core
{
    public interface IEntity : IDisposable
    {
        public IModel Model { get; }
        public void BindModel(IModel model);
        public void OnCreate();
        public ITransform Transform { get; }
        public IGameObject GameObject { get; }
    }
}