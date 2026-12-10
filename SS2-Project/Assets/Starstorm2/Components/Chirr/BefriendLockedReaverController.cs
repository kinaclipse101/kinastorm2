using System.Collections.Generic;
using R2API;
using RoR2;
using SS2;
using SS2.Components;
using UnityEngine;
using UnityEngine.Networking;

namespace Starstorm2.Components.Chirr
{
    public class BefriendLockedReaverController : MonoBehaviour
    {
        public static List<BefriendLockedReaverController> instances = new List<BefriendLockedReaverController>();
        public static CharacterBodyAPI.ModdedBodyFlag achievementBefriendFlag = CharacterBodyAPI.ReserveBodyFlag();
        public GameObject capsuleObject;
        public string pathTarget;
        public HurtBox hurtBox;
        public CharacterBody dummyBody;
        public CapsuleCollider capsuleCollider;

        public ChirrFriendTracker chirrFriendTracker;
        public bool freedom;
        private float timer;
        public GameObject frozenReaver;

        public void Start()
        {
            instances.Add(this);
            dummyBody = GetComponent<CharacterBody>();
            dummyBody.modelLocator.modelTransform.gameObject.SetActive(false);
            frozenReaver = GameObject.Find(pathTarget);
            dummyBody.transform.position = frozenReaver.transform.position;

            //bullseye thing only takes into account the transform not the actual collider itself .,., 
            capsuleObject = new GameObject("chirrIndicatorGrabber");
            capsuleObject.transform.SetParent(frozenReaver.transform, false);
            capsuleObject.transform.localPosition = new Vector3(0f, 5f, 0f);
            
            capsuleCollider = capsuleObject.AddComponent<CapsuleCollider>();
            capsuleCollider.radius = 2.72f;
            capsuleCollider.height = 2.72f;
            
            hurtBox = capsuleObject.AddComponent<HurtBox>();
            hurtBox.healthComponent = dummyBody.healthComponent;
            hurtBox.isBullseye = true;
            hurtBox.teamIndex = TeamIndex.Monster;
            hurtBox.enabled = false;
            hurtBox.enabled = true;

            dummyBody.mainHurtBox = hurtBox;
            HG.ArrayUtils.ArrayAppend(ref dummyBody.hurtBoxGroup.hurtBoxes, hurtBox);
            
            ChirrFriendOrb.FriendOrbLand += BefriendedBody;
        }
        
        private void BefriendedBody(ChirrFriendTracker tracker, CharacterBody body)
        {
            if (body.baseNameToken != RoR2Content.BodyPrefabs.NullifierBody.baseNameToken) return;
            SS2Log.Debug("landed network ? " + NetworkServer.active);
            BefriendLockedReaverNetwork.instance.CmdCallReaverUnlocked(tracker.characterBody);
        }

        public void FixedUpdate()
        {
            if (!freedom) return;
            
            timer += Time.fixedDeltaTime;
            if (timer < 3f) return;
            
            frozenReaver.transform.parent.gameObject.SetActive(false);
            gameObject.SetActive(false);
            
            EffectManager.SpawnEffect(EffectCatalog.FindEffectIndex("NullifierDeathBombExplosion"), new EffectData()
            {
                origin = gameObject.transform.position,
            }, false);
            EffectManager.SimpleEffect(SS2Assets.LoadAsset<GameObject>("ShopkeeperKickFromShopExplosion", SS2Bundle.Chirr), 
                base.transform.position, 
                Util.QuaternionSafeLookRotation(Vector3.up),
                transmit: false);
            Util.PlaySound("Stop_nullifier_death_vortex_loop", gameObject);
            
            if (!chirrFriendTracker.characterBody.master.TryGetComponent(out BefriendLockedReaverMission missionController))
            {
                missionController = chirrFriendTracker.characterBody.master.gameObject.AddComponent<BefriendLockedReaverMission>();
            }
            missionController.FreedomSpawn(gameObject.transform.position, "NullifierAllyMaster");
        }

        public void OnDestroy()
        {
            instances.Remove(this);
            ChirrFriendOrb.FriendOrbLand -= BefriendedBody;
        }
    }
}