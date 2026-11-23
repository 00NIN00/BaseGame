using System;
using _Project.Develop.Runtime.Configs.Gameplay.Levels;
using _Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Configs.Gameplay.Stages
{
    public class StageProviderService : IDisposable
    {
        private ReactiveVariable<int> _currentStageNumber = new();
        private ReactiveVariable<StageResults> _currentStageResult = new();

        private LevelConfig _levelConfig;
        private StagesFactory _stageFactory;

        private IStage _currentStage;

        private IDisposable _stageEndedDisposable;  
        
        public StageProviderService(LevelConfig levelConfig,
            StagesFactory stageFactory)
        {
            _levelConfig = levelConfig;
            _stageFactory = stageFactory;
        }

        public IReadOnlyReactiveValue<int> CurrentStageNumber => _currentStageNumber;
        public IReadOnlyReactiveValue<StageResults> CurrentStageResult => _currentStageResult;

        public int StagesCount => _levelConfig.StageConfigs.Count;

        public bool HasNextStage() => CurrentStageNumber.Value < StagesCount;
        
        public void SwitchToNext()
        {
            if (HasNextStage() == false)
                throw new InvalidOperationException();
            
            if(_currentStage != null)
                CleanupCurrent();
            
            _currentStageNumber.Value++;
            _currentStageResult.Value = StageResults.Uncompleted;
            
            _currentStage = _stageFactory.Create(_levelConfig.StageConfigs[_currentStageNumber.Value - 1]);
        }

        public void StartCurrent()
        {
            _stageEndedDisposable = _currentStage.Compiled.Subscribe(OnStageCompleted);
            _currentStage.Start();
        }

        private void OnStageCompleted()
        {
            _currentStageResult.Value = StageResults.Completed;
        }

        public void UpdateCurrent(float deltaTime) => _currentStage.Update(deltaTime);
        
        public void CleanupCurrent() => _currentStage.Cleanup();

        public void Dispose()
        {
            _currentStage?.Dispose();
            _stageEndedDisposable?.Dispose();
        }
    }
}