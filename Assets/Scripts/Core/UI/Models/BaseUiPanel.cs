using System;
using Core.UI.View;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Core.UI.Models
{
    public class BaseUiPanel<T> : IUiPanel where T : BaseView
    {
        protected T _viewPrefab;
        protected T _view;
        
        public Type PanelType => _viewPrefab.GetType();
        public virtual void OnCreate(Canvas canvas)
        {
            _view = Object.Instantiate(_viewPrefab, canvas.transform);
            _view.gameObject.SetActive(false);
        }

        public virtual void OnShow(){}

        public BaseUiPanel(T viewPrefab)
        {
            _viewPrefab = viewPrefab;
        }

        public virtual void Dispose(){}
    }
}