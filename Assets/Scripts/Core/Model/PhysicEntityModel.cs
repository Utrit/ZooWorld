using Core.Interactions;
using R3;
using UnityEngine;

namespace Core.Model
{
    public class PhysicEntityModel : GenericEnityModel
    {
        protected PhysicMonoEntity _physicView;
        readonly CompositeDisposable _disposable = new ();
        public PhysicMonoEntity PhysicView => _physicView;
        
        public void BindPhysicView(PhysicMonoEntity view)
        {
            _physicView = view;
            _view = _physicView;
            _physicView.CollisionEnter.Subscribe(OnCollisionEnter).AddTo(_disposable);
            BindView(_physicView);
        }
        
        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.TryGetComponent(out IEntity entity))
            {
                entity.Model.Visit(this);
            }
        }

        public override void Dispose()
        {
            _disposable.Dispose();
            _view.Dispose();
        }
        
        public override void Visit(IVisitor visitor)
        {
            visitor.Accept(this);
        }

        public override void OnRent()
        {
            _physicView.Rigidbody.velocity = Vector3.zero;
            _physicView.Rigidbody.angularVelocity = Vector3.zero;
            _view.GameObject.Active = true;
        }

        public override void OnReturn()
        {
            _view.GameObject.Active = false;
        }
    }
}