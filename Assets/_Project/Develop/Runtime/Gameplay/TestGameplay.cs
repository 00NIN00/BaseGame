using System;
using _Project.Develop.Runtime.Configs.Gameplay.Entities;
using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.Features.AI;
using _Project.Develop.Runtime.Gameplay.Features.AI.States;
using _Project.Develop.Runtime.Gameplay.Features.Enemies;
using _Project.Develop.Runtime.Gameplay.Features.MainHero;
using _Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Utilities.Conditions;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay
{
    public class TestGameplay : MonoBehaviour
    {
        private DIContainer _container;
        private EntitiesFactory _entitiesFactory;
        private BrainsFactory _brainsFactory;

        [SerializeField] private HeroConfig _heroConfig;
        [SerializeField] private StageConfig _stageConfig;
        
        private StagesFactory _stagesFactory;
        private IStage _stage;
        
        private MainHeroFactory  _mainHeroFactory;
        private EnemiesFactory _enemiesFactory;
        
        private EntitiesLiveContext _entitiesLiveContext;
        
        private Entity _hero;
        private Entity _ghost;
        private Entity _entity2;
        
        private Entity _teleportingCharacter;
        
        private bool _isRunning;
        
        public void Initialize(DIContainer container)
        {
            _container = container;
            _entitiesFactory = _container.Resolve<EntitiesFactory>();
            _brainsFactory = _container.Resolve<BrainsFactory>();
            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            
            _mainHeroFactory = _container.Resolve<MainHeroFactory>();
            _enemiesFactory = _container.Resolve<EnemiesFactory>();
            
            _stagesFactory = _container.Resolve<StagesFactory>();
        }

        public void Run()
        {
            _hero = _mainHeroFactory.Create(Vector3.zero);

            _stage = _stagesFactory.Create(_stageConfig);
            _stage.Compiled.Subscribe(OnCompleted);
            _stage.Start();
            // _ghost = _enemiesFactory.Create(Vector3.zero + Vector3.forward * 5, _ghostConfig);
            
            _teleportingCharacter = _entitiesFactory.CreateTeleportingCharacter(Vector3.zero + Vector3.forward * 10);
          
            
            // _entity2 = _entitiesFactory.CreateNewCharacter(Vector3.zero + Vector3.back * 5);
            // _entity = _entitiesFactory.CreateTestPlayerEntity(Vector3.zero);
            
            _isRunning = true;
        }

        private void OnCompleted()
        {
            Debug.Log("OnCompleted");
            _stage.Cleanup();
        }

        private void Update()
        {
            if (_isRunning== false)
                return;

            _stage.Update(Time.deltaTime);
            
            // if (UnityEngine.Input.GetKeyDown(KeyCode.Space))
            //     _entity.TakeDamageRequest.Invoke(50);
            //
            // if (UnityEngine.Input.GetKeyDown(KeyCode.R))
            //     _entity.StartAttackRequest.Invoke();
            
            // if (UnityEngine.Input.GetKeyDown(KeyCode.S))
            //     _entity2.SpendEnergyRequest.Invoke(10);
            //
            // if (UnityEngine.Input.GetKeyDown(KeyCode.A))
            // {
            //     Debug.Log("🔄 Запрос телепортации отправлен");
            //     _entity2.TeleportRequest.Invoke();
            // }

            if (UnityEngine.Input.GetKeyDown(KeyCode.I))
                _brainsFactory.CreateGhostBrain(_ghost);

            if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha8))
                _brainsFactory.CreateMainHeroBrain(_hero, new NearestDamageableTargetSelector(_hero));

            if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha7))
                _brainsFactory.CreateManualHeroBrain(_hero);

            if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha4))
                _brainsFactory.CreateTeleportingCharacterBrain(_teleportingCharacter, new FindRandomTeleportPoint(_teleportingCharacter));
            
            if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha5))
                _brainsFactory.CreateTeleportingCharacterBrain(_teleportingCharacter, new FindLowestHpTeleportPoint(_teleportingCharacter, _entitiesLiveContext));
        }
    }
}