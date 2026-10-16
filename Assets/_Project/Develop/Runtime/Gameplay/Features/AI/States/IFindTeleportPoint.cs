using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public interface IFindTeleportPoint
    {
        bool TryGetPoint(out Vector3 point);
    }
}