using System;
using R2API;
using RoR2;
using SS2.Components;
using SS2.Unlocks.Chirr;
using UnityEngine;
using UnityEngine.Networking;

namespace Starstorm2.Components.Chirr
{
    public class BefriendAltarNetwork : NetworkBehaviour
    {
        [SyncVar(hook = nameof(RecievedBefriendChirr))] public GameObject chirrBefriended;
        public static BefriendAltarNetwork instance;
        public static Action<CharacterBody> grantAchievement;

        public void RecievedBefriendChirr(GameObject chirrBefriended)
        {
            grantAchievement?.Invoke(chirrBefriended.GetComponent<CharacterBody>());
        }
        
        public void OnEnable()
        {
            instance = this;
            GameObject skeletonObject = GameObject.Find("HOLDER: Hidden Altar Stuff/AltarCenter/AltarSkeletonBody");
            skeletonObject.GetComponent<GameObjectUnlockableFilter>().active = false;
            skeletonObject.SetActive(true);
            skeletonObject.GetComponent<CharacterBody>().AddModdedBodyFlag(BefriendLockedReaverController.achievementBefriendFlag);
            
            ChirrFriendOrb.FriendOrbLand += BefriendedBody;
        }

        private void BefriendedBody(ChirrFriendTracker tracker, CharacterBody body)
        {
            if (body.baseNameToken != RoR2Content.BodyPrefabs.AltarSkeletonBody.baseNameToken) return;
            RpcAddAltarController(tracker, body);
        }

        [ClientRpc]
        private void RpcAddAltarController(ChirrFriendTracker tracker, CharacterBody body)
        {
            BefriendAltarController bac = body.gameObject.AddComponent<BefriendAltarController>();
            bac.chirrTracker = tracker;
            bac.Befriend();
        }

        public void OnDisable()
        {
            instance = null;
            ChirrFriendOrb.FriendOrbLand -= BefriendedBody;
        }
    }
}