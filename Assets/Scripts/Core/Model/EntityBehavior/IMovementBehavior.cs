namespace Core.Model.EntityBehavior
{
    public interface IMovementBehavior
    {
        public void SetOwner(IModel owner);
        public void Tick(float deltaTime);
        public void OnCreate();
    }
}