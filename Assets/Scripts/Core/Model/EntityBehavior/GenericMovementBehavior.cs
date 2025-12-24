namespace Core.Model.EntityBehavior
{
    public class GenericMovementBehavior<T> : IMovementBehavior where T : class, IModel
    {
        public virtual void Tick(float deltaTime){}
        protected T _owner;
        
        public void SetOwner(IModel owner)
        {
            _owner = owner as T;
        }

        public virtual void OnCreate(){}
    }
}