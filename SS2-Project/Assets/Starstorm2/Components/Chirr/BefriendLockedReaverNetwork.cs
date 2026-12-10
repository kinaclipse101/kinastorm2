using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MSU;
using On.EntityStates.NullifierMonster;
using R2API;
using RoR2;
using RoR2.Projectile;
using RoR2.UI;
using SS2;
using SS2.Components;
using SS2.Unlocks.Chirr;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using Object = UnityEngine.Object;

namespace Starstorm2.Components.Chirr
{
    public class BefriendLockedReaverNetwork : NetworkBehaviour
    {
        public static BefriendLockedReaverNetwork instance;

        public void OnEnable()
        {
            instance = this;
            
            foreach (var pcmc in PlayerCharacterMasterController.instances)
            {
                if (pcmc.master.GetComponent<BefriendLockedReaverMission>() != null)
                    return;
            }
            
            //didd i think there were only two reavers when writing the achievement and didnt want to change it ?? whatttttt noooooo ..,.,
            GameObject lockedReaver3 = GameObject.Find("HOLDER: Starting Cave/HOLDER: Arena Entrance/LockedNullifier (2)");
            if(lockedReaver3)
                lockedReaver3.SetActive(false);
            GameObject lockedReaver4 = GameObject.Find("HOLDER: Starting Cave/HOLDER: Arena Entrance/LockedNullifier (4)");
            if(lockedReaver4)
                lockedReaver4.SetActive(false);
        }

        [Command]
        public void CmdCallReaverUnlocked(CharacterBody body)
        {
            RpcReaverUnlocked(body);
        }

        [ClientRpc]
        public void RpcReaverUnlocked(CharacterBody body)
        {
            var tracker = body.GetComponent<ChirrFriendTracker>();
            foreach (var controller in BefriendLockedReaverController.instances)
            {
                controller.chirrFriendTracker = tracker;
                SS2Log.Debug("befriended void reaver body !!");
                controller.hurtBox.enabled = false;
                
                Animator reaverAnimator = controller.frozenReaver.GetComponent<Animator>();
                reaverAnimator.runtimeAnimatorController = ChirrDrownedAchievement.reaverFreedom;
                
                Util.PlaySound("Play_nullifier_death_vortex_loop", controller.frozenReaver);
                EffectManager.SimpleEffect(SS2Assets.LoadAsset<GameObject>("ReaverFreedomPreExplosion", SS2Bundle.Chirr), controller.capsuleObject.transform.position, Util.QuaternionSafeLookRotation(Vector3.up), transmit: false);

                controller.freedom = true;
            }
        }
       
        private void OnDisable()
        {
            instance = null;
        }
    }
}