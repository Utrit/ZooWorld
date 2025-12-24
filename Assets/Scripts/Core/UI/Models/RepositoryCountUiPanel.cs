using System.Collections.Generic;
using Core.Model;
using Core.ScriptableObjects;
using Core.Services;
using Core.UI.View;
using R3;
using UnityEngine;
using VContainer;

namespace Core.UI.Models
{
    public class RepositoryCountUiPanel : BaseUiPanel<RepositoryCount>
    {
        [Inject] private IEntityRepositoryService _repositoryService;
        [Inject] private FactoryDataSO _factoryDataSO;
        private CompositeDisposable _compositeDisposable = new();
        private Dictionary<string, int> _entitysCount = new();
        
        public RepositoryCountUiPanel(RepositoryCount viewPrefab) : base(viewPrefab){}

        public override void OnCreate(Canvas canvas)
        {
            base.OnCreate(canvas);
            _repositoryService.OnEntityChanged.Subscribe(ObserveEntitys).AddTo(_compositeDisposable);
            foreach (var data in _factoryDataSO.EntityDatas)
            {
                _entitysCount.Add(data.EntityId, 0);
            }
            Redraw();
        }

        private void ObserveEntitys((IModel model, int count) change)
        {
            if (change.count > 0) return;
            _entitysCount[change.model.EntityTypeId] += 1;
            Redraw();
        }

        private void Redraw()
        {
            var text = "";
            foreach (var (key, value) in _entitysCount)
            {
                text += $"{key}: {value}\n";
            }
            _view.Text.text = text;
        }
        
        public override void OnShow()
        {
            _view.gameObject.SetActive(true);
        }

        public override void Dispose()
        {
            _compositeDisposable?.Dispose();
        }
    }
}