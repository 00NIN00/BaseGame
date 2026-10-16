using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using _Project.Develop.Runtime.Utilities.Conditions;
using _Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class FindLowestHpTeleportPoint : IFindTeleportPoint
    {
        private readonly Entity _entity;
        private readonly Transform _transform;
        private readonly ReactiveVariable<float> _teleportRadius;
        
        private readonly EntitiesLiveContext _entitiesLiveContext;

        public FindLowestHpTeleportPoint(Entity entity, EntitiesLiveContext entitiesLiveContext)
        {
            _entity = entity;
            _transform = entity.Transform;
            _teleportRadius = entity.TeleportRadius;
            
            _entitiesLiveContext = entitiesLiveContext;
        }

        public bool TryGetPoint(out Vector3 point)
        {
            point = default;

            Entity target = FindLowestHpTarget();
            if (target == null)
                return false;

            Vector3 direction = target.Transform.position - _transform.position;
            direction.y = 0f;

            point = _transform.position + Vector3.ClampMagnitude(direction, _teleportRadius.Value);
            return true;
        }

        private Entity FindLowestHpTarget()
        {
            Entity selectedTarget = null;
            float lowestHp = float.PositiveInfinity;

            foreach (Entity target in _entitiesLiveContext.Entities)
            {
                if (CanSelectTarget(target) == false)
                    continue;

                float hp = target.CurrentHealth.Value;

                if (hp < lowestHp)
                {
                    lowestHp = hp;
                    selectedTarget = target;
                }
            }

            return selectedTarget;
        }
        
        private bool CanSelectTarget(Entity target)
        {
            if (target == _entity)
                return false;

            if (target.HasComponent<TakeDamageRequest>() == false)
                return false;

            if (target.TryGetCanApplyDamage(
                    out ICompositeCondition canApplyDamage))
            {
                return canApplyDamage.Evaluate();
            }

            return true;
        }
    }
}