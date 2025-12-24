using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Core.Services
{
    public class GameEntityTickService : ITickable
    {
        [Inject] IEntityRepositoryService _entityRepositoryService;
        
        public void Tick()
        {
            foreach (var (uid, model) in _entityRepositoryService.Models)
            {
                model.OnTick(Time.deltaTime);
            }
        }
    }
}