using System;
using System.Collections.Generic;
using Core.Pools;
using Core.ScriptableObjects;
using Core.Structs;
using MessagePipe;
using R3;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Core.Services
{
    public interface IEntityFactory
    {
        public uint GetEntityId();
    }

    public class EntityFactoryService : IEntityFactory, IStartable, IDisposable
    {
        [Inject] private IEntityRepositoryService _repository;
        [Inject] private ISubscriber<CreateEntityMessage> _createEntityMessageSubscriber;
        [Inject] private ISubscriber<ReturnEntityMessage> _destroyEntityMessageSubscriber;
        [Inject] private FactoryDataSO _factoryDataSO;
        [Inject] private IObjectResolver _objectResolver;
        readonly CompositeDisposable _disposable = new ();
        private Dictionary<string, EntityCompositePool> _entityPools = new();
        private Dictionary<uint, EntityCompositePool> _entityPoolsById = new();
        private List<EntityCompositePool> _pools = new();
        private uint _entityId = 0;
        
        public void Start()
        {
            foreach (var data in _factoryDataSO.EntityDatas)
            {
                var pool = new EntityCompositePool();
                pool.SetPoolData(data, this, _objectResolver);
                _entityPools.Add(data.EntityId, pool);
                _pools.Add(pool);
            }
            _createEntityMessageSubscriber.Subscribe(OnCreateEntity).AddTo(_disposable);
            _destroyEntityMessageSubscriber.Subscribe(OnDestroyEntity).AddTo(_disposable);
        }

        private void OnCreateEntity(CreateEntityMessage message)
        {
            if (!_entityPools.TryGetValue(message.EntityId, out EntityCompositePool pool))
            {
                Debug.LogError("Unhandled entity type");
                return;
            }
            
            var model = pool.Rent();
            _entityPoolsById.Add(model.Uid, pool);
            _repository.AddEntity(model);
            model.Transform.Position = message.Position;
        }

        private void OnDestroyEntity(ReturnEntityMessage message)
        {
            var pool = _entityPoolsById[message.EntityId];
            pool.Return(message.Model);
            _entityPoolsById.Remove(message.EntityId);
        }
        
        public uint GetEntityId()
        {
            return _entityId++;
        }

        void IDisposable.Dispose()
        {
            _disposable.Dispose();
            foreach (var pool in _pools)
            {
                pool.Dispose();
            }
        }
    }
}