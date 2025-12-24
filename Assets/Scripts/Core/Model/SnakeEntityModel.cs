using Core.Model.EntityBehavior;
using Core.ScriptableObjects;
using Core.Services;
using Core.Structs;
using MessagePipe;
using VContainer;

namespace Core.Model
{
    public class SnakeEntityModel : BehaviorEntityModel
    {
        [Inject] private IGameLevelService _gameLevelService;
        [Inject] private IEntityCollisionResolveService _collisionResolve;
        [Inject] private IPublisher<RemoveEntityMessage> _publisher;
        [Inject] private IPublisher<InWorldTextMessage> _textPublisher;

        public IGameLevelService GameLevelService => _gameLevelService;
        public IEntityCollisionResolveService CollisionResolveService => _collisionResolve;
        public IPublisher<RemoveEntityMessage> Publisher => _publisher;
        public SnakeEntityConfig Config => _config;
        
        private SnakeEntityConfig _config;
        
        public override void OnCreate()
        {
            var snakeFrog = new SnakeFrogInteraction();
            snakeFrog.SetDecorator(new TextDecorator(_config.EatText, _config.EatTextTime, _textPublisher, _view.Transform));
            AddInteractionBehavior(snakeFrog);
            AddInteractionBehavior(new SnakeSnakeInteraction());
            AddMovementBehavior(new SnakeMovementBehavior());
        }

        public override void SetConfig(BaseEntityConfig config)
        {
            _config = config as SnakeEntityConfig;
        }
    }
}