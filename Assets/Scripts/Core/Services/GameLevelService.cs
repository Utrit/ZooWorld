using Core.Levels;
using Core.ScriptableObjects;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace Core.Services
{
    public interface IGameLevelService
    {
        Level CurrentLevel { get; }
    }
    
    public class GameLevelService : IGameLevelService, IInitializable 
    {
        [Inject] LevelsSO _levelsSO;
        
        public Level CurrentLevel => _level;
            
        private Level _level; 
        
        public void Initialize()
        {
            _level = Object.Instantiate(_levelsSO.Level);
        }
    }
}