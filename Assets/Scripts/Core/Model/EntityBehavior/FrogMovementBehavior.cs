using UnityEngine;
using Utils;

namespace Core.Model.EntityBehavior
{
    public class FrogMovementBehavior : GenericMovementBehavior<FrogEntityModel>
    {
        private float _jumpDelay;

        public override void Tick(float deltaTime)
        {
            _jumpDelay -= deltaTime;
            if (_jumpDelay > 0) return;
            if (_owner.PhysicView.Rigidbody.velocity.magnitude > 0.1f) return;
            var randomDirection = Random.insideUnitCircle.normalized.ToFlatVector3() * _owner.Config.JumpDistance;
            randomDirection.y = _owner.Config.JumpHeight;
            if (!IsInsideLevel(_owner.View.Transform.Position))
            {
                randomDirection = _owner.GameLevelService.CurrentLevel.transform.position - _owner.View.Transform.Position;
                randomDirection.Normalize();
                randomDirection *= _owner.Config.JumpHeight;
                randomDirection.y = _owner.Config.JumpHeight;
            }
            _owner.PhysicView.Rigidbody.velocity = randomDirection;
            _jumpDelay = _owner.Config.JumpDelayS;
        }
        
        private bool IsInsideLevel(Vector3 position)
        {
            var localPos = position - _owner.GameLevelService.CurrentLevel.LevelCenter.ToFlatVector3();
            if (localPos.x < -_owner.GameLevelService.CurrentLevel.LevelExtents.x ||
                localPos.x > _owner.GameLevelService.CurrentLevel.LevelExtents.x)
            {
                return false;
            }
            if (localPos.z < -_owner.GameLevelService.CurrentLevel.LevelExtents.y ||
                localPos.z > _owner.GameLevelService.CurrentLevel.LevelExtents.y)
            {
                return false;
            }
            return true;
        }
    }
}