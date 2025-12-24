using System;
using UnityEngine;

namespace Core.UI.Models
{
    public interface IUiPanel : IDisposable
    {
        public Type PanelType { get; }
        public void OnCreate(Canvas canvas);
        public void OnShow();
    }
}