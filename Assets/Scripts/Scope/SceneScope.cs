using VContainer;
using VContainer.Unity;

namespace Scope
{
    public class SceneScope : LifetimeScope
    {
        public MonoInstaller[] MonoInstallers;
        public SOInstaller[] SOInstallers;
        
        protected override void Configure(IContainerBuilder builder)
        {
            foreach (var installer in MonoInstallers)
            {
                if (Parent != null)
                {
                    Parent.Container.Inject(installer);
                }
                installer.Install(builder);
            }
            foreach (var installer in SOInstallers)
            {
                if (Parent != null)
                {
                    Parent.Container.Inject(installer);
                }
                installer.Install(builder);
            }
        }
    }
}