using System;
using System.Collections.Generic;
using Core.ScriptableObjects;
using Core.UI.Models;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace Core.Services
{
    public class UiService : IStartable
    {
        [Inject] private UiCanvasSO _uiCanvasSO;
        
        private Canvas _canvas;
        private Dictionary<Type, IUiPanel> _panels = new();
        private IEnumerable<IUiPanel> _panelsList;
        
        public UiService(IEnumerable<IUiPanel> panels)
        {
            foreach (var panel in panels)
            {
                _panels.Add(panel.GetType(), panel);
            }
            _panelsList = panels;
        }

        public void Start()
        {
            _canvas = Object.Instantiate(_uiCanvasSO.Canvas);
            foreach (var panel in _panelsList)
            {
                panel.OnCreate(_canvas);
                panel.OnShow();
            }
        }
    }
}