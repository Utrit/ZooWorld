namespace Core.Model.EntityBehavior
{
    public abstract class GenericInteractionBehavior<T1,T2> : IInteractionBehavior where T1:class, IModel where T2 : class, IModel
    {
        protected T1 _owner;
        protected IInteractionDecorator _decorator;
        private static IInteractionDecorator _emptyDecorator = new EmptyDecorator();
        
        public void SetOwner(IModel owner)
        {
            _owner = owner as T1;
        }
        
        protected T2 ResolveTarget(IModel visitor)
        {
            return visitor as T2;
        }

        public bool CanInteract(IModel target)
        {
            return target is T2;
        }

        public abstract bool Interact(IModel target);
        public IInteractionDecorator GetDecorator()
        {
            return _decorator ?? _emptyDecorator;
        }

        public void SetDecorator(IInteractionDecorator decorator)
        {
            _decorator = decorator;
        }
    }
}