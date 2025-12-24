using UnityEngine;
using Utils;

namespace Core.Model.EntityBehavior
{
    public class SnakeMovementBehavior : GenericMovementBehavior<SnakeEntityModel>
    {
        private Vector3 _dir;

        public override void OnCreate()
        {
            _dir = Random.insideUnitCircle.normalized.ToFlatVector3() * _owner.Config.Speed;
        }

        public override void Tick(float deltaTime)
        {
            _owner.PhysicView.Rigidbody.velocity = _dir;
            if (IsInsideLevel()) return;
            _dir = -_owner.View.Transform.Position.normalized * _owner.Config.Speed;
        }

        private bool IsInsideLevel()
        {
            var localPos = _owner.View.Transform.Position - _owner.GameLevelService.CurrentLevel.LevelCenter.ToFlatVector3();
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