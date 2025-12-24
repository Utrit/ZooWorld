using R3;
using UnityEngine;

namespace Core
{
    public class PhysicMonoEntity : MonoEntity
    {
        [SerializeField] private Rigidbody _rigidbody;
        
        private ReactiveCommand<Collision> _collisionEnter;
        
        public Rigidbody Rigidbody => _rigidbody;
        public ReactiveCommand<Collision> CollisionEnter => _collisionEnter;


        public override void OnCreate()
        {
            base.OnCreate();
            _collisionEnter = new ReactiveCommand<Collision>();
        }

        public void OnCollisionEnter(Collision other)
        {
            _collisionEnter.Execute(other);
        }

        public void OnDestroy()
        {
            _collisionEnter?.Dispose();
        }
    }
}