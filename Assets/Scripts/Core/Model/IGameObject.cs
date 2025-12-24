using UnityEngine;

namespace Core.Model
{
    public interface IGameObject
    {
        public bool Active { get; set; }
    }

    public class GameObjectWrapper : IGameObject
    {
        private GameObject _obj;

        public GameObjectWrapper(GameObject obj)
        {
            _obj = obj;
        }

        public bool Active
        {
            get => _obj.activeSelf;
            set => _obj.SetActive(value);
        }
    }
}