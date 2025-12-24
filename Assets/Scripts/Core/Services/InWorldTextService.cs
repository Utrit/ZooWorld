using System;
using System.Threading;
using Core.ScriptableObjects;
using Core.Structs;
using Cysharp.Threading.Tasks;
using MessagePipe;
using R3;
using TMPro;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace Core.Services
{
    public class InWorldTextService : IStartable, IDisposable
    {
        [Inject] private InWorldTextConfigSO _inWorldTextConfig;
        [Inject] private ISubscriber<InWorldTextMessage> _subscriber;
        private CompositeDisposable _disposable = new();
        private CancellationTokenSource _cts = new();
        
        public void Start()
        {
            _subscriber.Subscribe(OnMessageReceived).AddTo(_disposable);
        }

        private void OnMessageReceived(InWorldTextMessage message)
        {
            var obj = Object.Instantiate(_inWorldTextConfig.TextPrefab);
            var text = obj.GetComponent<TextMeshPro>();
            obj.transform.position = message.Position;
            text.text = message.Text;
            DelayDestroy(obj, message.Time).Forget();
        }

        private async UniTaskVoid DelayDestroy(GameObject obj, float delay)
        {
            await UniTask.Delay(Mathf.FloorToInt(delay * 1000), cancellationToken: _cts.Token);
            Object.DestroyImmediate(obj);
        }
        
        public void Dispose()
        {
            _disposable?.Dispose();
            _cts.Cancel();
            _cts.Dispose();
        }
    }
}