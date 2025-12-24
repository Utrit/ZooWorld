using System;
using System.Collections.Generic;
using Core.Model;
using Core.Structs;
using MessagePipe;
using R3;
using VContainer;
using VContainer.Unity;

namespace Core.Services
{
    public interface IEntityRepositoryService
    {
        Dictionary<uint, IModel> Models { get; }
        public void AddEntity(IModel model);
        public Observable<(IModel, int)> OnEntityChanged { get; }
    }
    
    public class EntityRepositoryService : IEntityRepositoryService, ILateTickable, IDisposable, IStartable
    {
        [Inject] ISubscriber<RemoveEntityMessage> _removeSubscriber;
        [Inject] IPublisher<ReturnEntityMessage> _publisher;
        private CompositeDisposable _compositeDisposable = new();
        private Dictionary<uint, IModel> _models = new();
        private List<IModel> _toRemove = new();
        private ReactiveCommand<(IModel, int)> _onEntityChanged = new();
        
        public Dictionary<uint, IModel> Models => _models;
        public Observable<(IModel, int)> OnEntityChanged => _onEntityChanged;

        public void Start()
        {
            _removeSubscriber.Subscribe(OnRemoveEntity).AddTo(_compositeDisposable);
        }
        
        public void AddEntity(IModel model)
        {
            _models.Add(model.Uid, model);
            _onEntityChanged.Execute((model, 1));
        }

        public void LateTick()
        {
            foreach (var remove in _toRemove)
            {
                _models.Remove(remove.Uid);
                _publisher.Publish(new ReturnEntityMessage(remove.Uid, remove));
                _onEntityChanged.Execute((remove, -1));
            }
            _toRemove.Clear();
        }

        private void OnRemoveEntity(RemoveEntityMessage message)
        {
            var model = _models[message.EntityId];
            if (_toRemove.Contains(model)) return;
            _toRemove.Add(model);
        }
        
        public void Dispose()
        {
            _compositeDisposable?.Dispose();
        }
    }
}