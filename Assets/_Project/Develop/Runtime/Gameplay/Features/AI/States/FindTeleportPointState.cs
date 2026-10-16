using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Utilities.Reactive;
using _Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class FindTeleportPointState : State, IUpdatableState
    {
        private readonly IFindTeleportPoint _findTeleportPoint;
        private readonly ReactiveVariable<Vector3> _selectedTeleportPoint;

        public bool HasPoint { get; private set; }

        public FindTeleportPointState(Entity entity, IFindTeleportPoint findTeleportPoint)
        {
            _findTeleportPoint = findTeleportPoint;
            _selectedTeleportPoint = entity.SelectedTeleportPoint;
        }

        public override void Enter()
        {
            base.Enter();

            HasPoint = _findTeleportPoint.TryGetPoint(out Vector3 point);

            if (HasPoint)
                _selectedTeleportPoint.Value = point;
        }

        public void Update(float deltaTime) { }
    }
}
