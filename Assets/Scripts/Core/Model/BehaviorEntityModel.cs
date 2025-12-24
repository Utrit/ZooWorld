using System.Collections.Generic;
using Core.Model.EntityBehavior;

namespace Core.Model
{
    public class BehaviorEntityModel : PhysicEntityModel, IModel
    {
        private List<IInteractionBehavior> _behaviors = new();
        private List<IMovementBehavior> _movements = new();
        
        protected void AddInteractionBehavior(IInteractionBehavior behavior)
        {
            behavior.SetOwner(this);
            _behaviors.Add(behavior);
        }

        protected void AddMovementBehavior(IMovementBehavior movementBehavior)
        {
            movementBehavior.SetOwner(this);
            movementBehavior.OnCreate();
            _movements.Add(movementBehavior);
        }

        public override void OnTick(float deltaTime)
        {
            foreach (var movement in _movements)
            {
                movement.Tick(deltaTime);
            }
        }

        public override void Accept(PhysicEntityModel visitor)
        {
            foreach (var behavior in _behaviors)
            {
                if (!behavior.CanInteract(visitor)) continue;
                if (!behavior.Interact(visitor)) continue;
                behavior.GetDecorator().Decorate();
                break;
            }
        }
    }
}