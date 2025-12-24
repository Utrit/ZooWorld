using System.Collections.Generic;
using Core.Model;
using VContainer.Unity;

namespace Core.Services
{
    public interface IEntityCollisionResolveService
    {
        public bool Resolve(IModel modelA, IModel modelB);
        public void AddCollision(IModel modelA, IModel modelB);
    }
    
    public class EntityCollisionResolveService : IEntityCollisionResolveService, ILateTickable
    {
        private Dictionary<string, bool> _collisionMap = new();
        
        public bool Resolve(IModel modelA, IModel modelB)
        {
            var pairKey = GetCollisionPair(modelA, modelB);
            return _collisionMap.ContainsKey(pairKey);
        }

        public void AddCollision(IModel modelA, IModel modelB)
        {
            var pairKey = GetCollisionPair(modelA, modelB);
            _collisionMap.Add(pairKey, true);
        }

        private string GetCollisionPair(IModel modelA, IModel modelB)
        {
            if (modelA.Uid > modelB.Uid) return $"{modelA.Uid}:{modelB.Uid}";
            return $"{modelB.Uid}:{modelA.Uid}";
        }
        
        public void LateTick()
        {
            _collisionMap.Clear();
        }
    }
}