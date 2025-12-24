using System;
using Core.Model;
using Core.Services;
using Core.Structs;
using UnityEngine;
using uPools;
using VContainer;
using Object = UnityEngine.Object;

namespace Core.Pools
{
    public class EntityCompositePool : ObjectPoolBase<IModel>
    {
        private Func<IModel> _createEntity;
        private FactoryEntityData _factoryEntityData;
        private IEntityFactory _entityFactory;
        private IObjectResolver _objectResolver;
        
        public void SetPoolData(FactoryEntityData data, IEntityFactory factory, IObjectResolver objectResolver)
        {
            _entityFactory = factory;
            _factoryEntityData = data;
            _objectResolver = objectResolver;
            var type = Type.GetType(_factoryEntityData.EnityModel);
            object model = Activator.CreateInstance(type);
            switch (model)
            {
                case PhysicEntityModel physicEntityModel:
                    _createEntity = CreatePhysicEntity;
                    break;
                default:
                    Debug.LogError("Unhandled entity type");
                    break;
            }
        }
        
        protected override IModel CreateInstance()
        {
            var entity = _createEntity();
            entity.OnCreate();
            return entity;
        }

        protected override void OnRent(IModel instance)
        {
            instance.OnRent();
        }

        protected override void OnReturn(IModel instance)
        {
            instance.OnReturn();
        }

        protected override void OnDestroy(IModel instance)
        {
            instance.Dispose();
        }

        private IModel CreatePhysicEntity()
        {
            var type = Type.GetType(_factoryEntityData.EnityModel);
            var model = Activator.CreateInstance(type) as PhysicEntityModel;
            model.SetConfig(_factoryEntityData.EntityConfig);
            model.SetUid(_entityFactory.GetEntityId());
            var view = Object.Instantiate(_factoryEntityData.EntityPrefab) as PhysicMonoEntity;
            view.OnCreate();
            model.BindPhysicView(view);
            _objectResolver.Inject(model);
            model.SetEntityTypeId(_factoryEntityData.EntityId);
            return model;
        }
    }
}