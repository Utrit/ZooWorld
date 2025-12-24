using Core.UI.Models;
using Core.UI.View;
using Scope;
using UnityEngine;
using VContainer;

namespace Core.Installers
{
    public class GameUiInstaller : MonoInstaller
    {
        [SerializeField] private RepositoryCount _repositoryCount;
        
        public override void Install(IContainerBuilder builder)
        {
            builder.Register<RepositoryCountUiPanel>(Lifetime.Singleton).WithParameter(_repositoryCount).AsImplementedInterfaces();
        }
    }
}