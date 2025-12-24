using Core.Interactions;
using Core.ScriptableObjects;

namespace Core.Model
{
    public class GenericEnityModel : IModel
    {    
        protected IEntity _view;
        protected uint _uid;
        protected string _entityTypeId;
        
        public IEntity View => _view;
        public string EntityTypeId => _entityTypeId;
        public ITransform Transform => _view.Transform;
        public uint Uid => _uid;
        
        public virtual void Dispose(){}

        public void SetUid(uint uid)
        {
            _uid = uid;
        }
        
        protected void BindView(IEntity view)
        {
            view.BindModel(this);
        }

        public virtual void OnRent()
        {
            _view.GameObject.Active = true;
        }

        public virtual void OnReturn()
        {
            _view.GameObject.Active = false;
        }

        public virtual void OnTick(float deltaTime){}
        public void SetEntityTypeId(string entityTypeId)
        {
            _entityTypeId = entityTypeId;
        }

        public virtual void OnCreate(){}
        public virtual void Accept(PhysicEntityModel physicEntityModel){}
        public virtual void Visit(IVisitor visitor){}
        public virtual void SetConfig(BaseEntityConfig config){}
    }
}