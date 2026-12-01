using System;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.MainHero
{
    public class MainHeroHolderService : IInitializable, IDisposable
    {
        private EntitiesLiveContext  _entitiesLiveContext;
        private ReactiveEvent<Entity> _heroRegistered = new();
        
        private Entity _mainHero;

        public MainHeroHolderService(EntitiesLiveContext entitiesLiveContext)
        {
            _entitiesLiveContext = entitiesLiveContext;
        }

        public ReactiveEvent<Entity> HeroRegistered => _heroRegistered;
        
        public Entity MainHero => _mainHero;

        public void Initialize()
        {
            _entitiesLiveContext.Added += OnEntityAdded;
        }

        private void OnEntityAdded(Entity entity)
        {
            if (entity.HasComponent<IsMainHero>())
            {
                _entitiesLiveContext.Added -= OnEntityAdded;
                _mainHero = entity;
                _heroRegistered?.Invoke(_mainHero);
            }    
        }
        
        public void Dispose()
        {
            _entitiesLiveContext.Added -= OnEntityAdded;
        }
    }
}