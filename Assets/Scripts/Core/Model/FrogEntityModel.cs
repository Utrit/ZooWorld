using Core.Model.EntityBehavior;
using Core.ScriptableObjects;
using Core.Services;
using UnityEngine;
using VContainer;

namespace Core.Model
{
    public class FrogEntityModel : BehaviorEntityModel
    {
        [Inject] private IGameLevelService _gameLevelService;
        
        private Vector3 _dir;
        private FrogEntityConfig _config;

        public IGameLevelService GameLevelService => _gameLevelService;
        public FrogEntityConfig Config => _config;

        public override void OnCreate()
        {
            AddInteractionBehavior(new FrogFrogInteraction());
            AddMovementBehavior(new FrogMovementBehavior());
        }

        public override void SetConfig(BaseEntityConfig config)
        {
            _config = config as FrogEntityConfig;
        }
    }
}