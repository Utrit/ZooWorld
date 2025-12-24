namespace Core.Model.EntityBehavior
{
    public class FrogFrogInteraction : GenericInteractionBehavior<FrogEntityModel, FrogEntityModel>
    {
        public override bool Interact(IModel target)
        {
            var frog = ResolveTarget(target);
            var dir = (_owner.Transform.Position - frog.Transform.Position).normalized;
            dir *= 10;
            dir.y = 3;
            _owner.PhysicView.Rigidbody.velocity = dir;
            return true;
        }
    }
}