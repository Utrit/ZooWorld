using Core.Services;
using MessagePipe;
using Scope;
using VContainer;

namespace Core.Installers
{
    public class GameInstaller : MonoInstaller
    {
        public override void Install(IContainerBuilder builder)
        {
            builder.Register<EntityFactoryService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<EntityRepositoryService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<GameLevelService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<RandomEntitySpawnerService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<GameEntityTickService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<EntityCollisionResolveService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<InWorldTextService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<UiService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.RegisterMessagePipe();
        }
    }
}