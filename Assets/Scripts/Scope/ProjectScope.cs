using VContainer;
using VContainer.Unity;

namespace Scope
{
    public class ProjectScope : LifetimeScope
    {
        public MonoInstaller[] MonoInstallers;
        public SOInstaller[] SOInstallers;
        
        protected override void Configure(IContainerBuilder builder)
        {
            foreach (var installer in MonoInstallers)
            {
                installer.Install(builder);
            }
            foreach (var installer in SOInstallers)
            {
                installer.Install(builder);
            }
        }
    }
}

