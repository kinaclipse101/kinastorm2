using System;
using R2API;
using RoR2;
using SS2;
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
        private GameObject skeletonObject;

        public void RecievedBefriendChirr(GameObject chirrBefriendedNew)
        {
            grantAchievement?.Invoke(chirrBefriended.GetComponent<CharacterBody>());
        }
        
        public void OnEnable()
        {
            instance = this;
            
            skeletonObject = GameObject.Find("HOLDER: Hidden Altar Stuff/AltarCenter/AltarSkeletonBody");
            skeletonObject.GetComponent<GameObjectUnlockableFilter>().active = false;
            skeletonObject.SetActive(true);
            skeletonObject.GetComponent<CharacterBody>().AddModdedBodyFlag(BefriendLockedReaverController.achievementBefriendFlag);
            
            SS2Log.Debug("aefn s dfsd");
            ChirrFriendOrb.FriendOrbLandServer += BefriendedBody;
        }

        private void BefriendedBody(ChirrFriendTracker tracker, CharacterBody body)
        {
            SS2Log.Debug("sdg dgfd fgd gf");
            if (body.baseNameToken != RoR2Content.BodyPrefabs.AltarSkeletonBody.baseNameToken) return;
            
            RpcAddAltarController(tracker.gameObject);
        }

        [ClientRpc]
        private void RpcAddAltarController(GameObject body)
        {
            SS2Log.Debug("added rp kdsf jfnkjdnf k");
            BefriendAltarController bac = skeletonObject.AddComponent<BefriendAltarController>();
            bac.chirrTracker = body.GetComponent<ChirrFriendTracker>();
            bac.Befriend();
        }

        public void OnDisable()
        {
            instance = null;
            ChirrFriendOrb.FriendOrbLandServer -= BefriendedBody;
        }
    }
}