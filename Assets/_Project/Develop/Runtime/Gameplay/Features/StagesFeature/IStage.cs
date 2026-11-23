using System;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.StagesFeature
{
    public interface IStage : IDisposable
    {
        IReadonlyEvent Compiled { get; }
        
        void Start();
        void Update(float deltaTime);
        void Cleanup();
    }
}