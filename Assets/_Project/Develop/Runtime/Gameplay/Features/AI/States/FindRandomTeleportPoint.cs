using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class FindRandomTeleportPoint : IFindTeleportPoint
    {
        private readonly Transform _transform;
        private readonly ReactiveVariable<float> _teleportRadius;

        public FindRandomTeleportPoint(Entity entity)
        {
            _transform = entity.Transform;
            _teleportRadius = entity.TeleportRadius;
        }

        public bool TryGetPoint(out Vector3 point)
        {
            point = GetRandomPointInRadius(_transform.position, _teleportRadius.Value);
            return true;
        }

        private Vector3 GetRandomPointInRadius(Vector3 center, float radius)
        {
            Vector2 randomCircle = Random.insideUnitCircle * radius;
            return center + new Vector3(randomCircle.x, 0, randomCircle.y);
        }
    }
}
