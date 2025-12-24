namespace Core.Model.EntityBehavior
{
    public interface IInteractionBehavior
    {
        public void SetOwner(IModel owner);
        public bool CanInteract(IModel target);
        public bool Interact(IModel target);
        public IInteractionDecorator GetDecorator();
        public void SetDecorator(IInteractionDecorator decorator);
    }
}