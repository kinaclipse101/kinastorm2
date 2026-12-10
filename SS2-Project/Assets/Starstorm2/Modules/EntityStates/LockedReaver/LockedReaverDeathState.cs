using RoR2.Projectile;
using UnityEngine;
using UnityEngine.Networking;

namespace EntityStates.LockedReaver
{
    public class LockedReaverDeathState : EntityStates.NullifierMonster.DeathState
    {
        public override void OnEnter()
        {
            
            muzzleTransform = FindModelChild(muzzleName);
        }
    }
}