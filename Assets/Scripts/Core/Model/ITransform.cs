using UnityEngine;

namespace Core.Model
{
    public interface ITransform
    {
        public Vector3 Position { get; set; }
    }

    public class TransformWrapper : ITransform
    {
        private Transform _transform;

        public TransformWrapper(Transform transform)
        {
            _transform = transform;
        }

        public Vector3 Position
        {
            get => _transform.position; 
            set => _transform.position = value;
        }
    }
}