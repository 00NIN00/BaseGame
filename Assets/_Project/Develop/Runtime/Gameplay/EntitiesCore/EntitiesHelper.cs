using _Project.Develop.Runtime.Gameplay.Features.TeamsFeature;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.EntitiesCore
{
    public class EntitiesHelper
    {
        public static bool TryTakeDamageFrom(Entity source, Entity damageable, float damage)
        {
            if (damageable.TryGetTakeDamageRequest(out ReactiveEvent<float> takeDamageRequest) == false)
                return false;

            if (source.TryGetTeam(out ReactiveVariable<Teams> soursTeam) && damageable.TryGetTeam(out ReactiveVariable<Teams> damageableTeam))
            {
                if (soursTeam.Value == damageableTeam.Value)
                    return false;
            }
            
            takeDamageRequest.Invoke(damage);
            return true;
        }
    }
}