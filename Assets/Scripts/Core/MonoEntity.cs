using Core.Model;
using UnityEngine;

namespace Core
{
    public class MonoEntity : MonoBehaviour, IEntity
    {
        [SerializeField] private Transform _transform;
        
        private IModel _model;
        private ITransform _transformWrapper;
        private IGameObject _gameObjectWrapper;
        
        public ITransform Transform => _transformWrapper;
        public IGameObject GameObject => _gameObjectWrapper;
        public IModel Model => _model;

        public void BindModel(IModel model)
        {
            _model = model;
        }

        public virtual void OnCreate()
        {
            _transformWrapper = new TransformWrapper(_transform);
            _gameObjectWrapper = new GameObjectWrapper(_transform.gameObject);
        }

        public void Dispose()
        {
            if (!_transform || !_transform.gameObject) return;
            
            Destroy(_transform.gameObject);
        }
    }
}
