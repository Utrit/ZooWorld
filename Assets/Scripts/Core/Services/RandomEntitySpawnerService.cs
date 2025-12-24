using System;
using System.Threading;
using Core.ScriptableObjects;
using Core.Structs;
using Cysharp.Threading.Tasks;
using MessagePipe;
using Utils;
using VContainer;
using VContainer.Unity;

namespace Core.Services
{
    
    
    public class RandomEntitySpawnerService : IPostStartable, IDisposable
    {
        [Inject] private IGameLevelService _gameLevelService;
        [Inject] private IPublisher<CreateEntityMessage> _entityPublisher;
        [Inject] private RandomSpawnerSO _randomSpawnerSO;
        
        private CancellationTokenSource _cts = new();
        
        public void PostStart()
        {
            SecondsTick(_cts.Token).Forget();
        }

        private async UniTaskVoid SecondsTick(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                _entityPublisher.Publish(new CreateEntityMessage
                {
                    EntityId = _randomSpawnerSO.SpawnPool[UnityEngine.Random.Range(0, _randomSpawnerSO.SpawnPool.Length)],
                    Position = _gameLevelService.CurrentLevel.LevelCenter.ToFlatVector3() + _gameLevelService.CurrentLevel.LevelExtents.GetRandomVector()
                });
                await UniTask.Delay(UnityEngine.Random.Range(_randomSpawnerSO.SpawnTimingMsMin, _randomSpawnerSO.SpawnTimingMsMax), DelayType.Realtime, PlayerLoopTiming.Update, ct);
            }
        }
        
        public void Dispose()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }
    }
}