using Core.Structs;

namespace Core.Model.EntityBehavior
{
    public class SnakeSnakeInteraction : GenericInteractionBehavior<SnakeEntityModel, SnakeEntityModel>
    {
        public override bool Interact(IModel target)
        {
            var snake = ResolveTarget(target);
            
            if (_owner.CollisionResolveService.Resolve(_owner, snake)) return false;
            _owner.CollisionResolveService.AddCollision(_owner, snake);
            _owner.Publisher.Publish(new RemoveEntityMessage(snake.Uid));
            
            return true;
        }
    }
}