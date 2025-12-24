using Core.Structs;

namespace Core.Model.EntityBehavior
{
    public class SnakeFrogInteraction : GenericInteractionBehavior<SnakeEntityModel, FrogEntityModel>
    {
        public override bool Interact(IModel target)
        {
            var frog = ResolveTarget(target);
            
            _owner.Publisher.Publish(new RemoveEntityMessage(frog.Uid));
            return true;
        }
    }
}