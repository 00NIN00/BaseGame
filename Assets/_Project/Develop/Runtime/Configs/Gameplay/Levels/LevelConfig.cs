using System.Collections.Generic;
using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using _Project.Develop.Runtime.Gameplay;
using UnityEngine;

namespace _Project.Develop.Runtime.Configs.Gameplay.Levels
{
    [CreateAssetMenu(fileName = "ConfigLevel ", menuName = "Configs/Gameplay/Levels/NewConfigLevel", order = 0)]
    public class LevelConfig : ScriptableObject
    {
        [SerializeField] private List<StageConfig> _stageConfigs;
        
        public IReadOnlyList<StageConfig> StageConfigs => _stageConfigs;
    }
}