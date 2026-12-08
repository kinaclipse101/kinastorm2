using System.Collections.Generic;
using R2API;
using RoR2;
using SS2;
using SS2.Components;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace Starstorm2.Components.Chirr
{
    public class BefriendLockedReaverController : MonoBehaviour
    {
        public static CharacterBodyAPI.ModdedBodyFlag achievementBefriendFlag = CharacterBodyAPI.ReserveBodyFlag();
        public static List<BefriendLockedReaverController> instances = new();
        public GameObject capsuleObject;
        public string reaverName;
        public HurtBox hurtBox;
        public CharacterBody dummyBody;
        public CapsuleCollider capsuleCollider;

        private ChirrFriendTracker chirrFriendTracker;
        private bool freedom;
        private float timer;
        
        public void Run()
        {
            //bullseye thing only takes into account the transform not the actual collider itself .,., 
            capsuleObject = new GameObject("chirrIndicatorGrabber");
            capsuleObject.transform.SetParent(transform, false);
            capsuleObject.transform.localPosition = new Vector3(0f, 5f, 0f);
            
            capsuleCollider = capsuleObject.AddComponent<CapsuleCollider>();
            capsuleCollider.radius = 2.72f;
            capsuleCollider.height = 2.72f;
            capsuleCollider.center = new Vector3(0f, 6f, 0f);
            
            GameObject lockedReaverDummy = GameObject.Find("reaverName");
            if (NetworkServer.active)
            {
                lockedReaverDummy = Instantiate(RoR2Content.BodyPrefabs.NullifierBody.gameObject);
                lockedReaverDummy.name = reaverName; 
                
                dummyBody = lockedReaverDummy.GetComponent<CharacterBody>();
                dummyBody.bodyFlags = CharacterBody.BodyFlags.Buddha;
                dummyBody.AddModdedBodyFlag(achievementBefriendFlag);
                dummyBody.teamComponent.teamIndex = TeamIndex.Monster;
                dummyBody.modelLocator.modelTransform.gameObject.SetActive(false);
                
                Destroy(lockedReaverDummy.GetComponent<CharacterDeathBehavior>());
                Destroy(lockedReaverDummy.GetComponent<KinematicCharacterController.KinematicCharacterMotor>());
                lockedReaverDummy.GetComponent<CharacterMotor>().enabled = false;
                
                lockedReaverDummy.transform.position = transform.position;
 
                NetworkServer.Spawn(lockedReaverDummy);
            }
            else if(!lockedReaverDummy)
            {
                SS2Log.Error("couldnt find lockedreaverdummy client");
                return;
            }
            
            //dummyBody ??= lockedReaverDummy.GetComponent<CharacterBody>();
            
            hurtBox = capsuleObject.AddComponent<HurtBox>();
            hurtBox.healthComponent = dummyBody.healthComponent;
            hurtBox.isBullseye = true;
            hurtBox.teamIndex = TeamIndex.Monster;
            hurtBox.enabled = false;
            hurtBox.enabled = true;

            dummyBody.mainHurtBox = hurtBox;
            HG.ArrayUtils.ArrayAppend(ref dummyBody.hurtBoxGroup.hurtBoxes, hurtBox);
        }

        public void OnEnable()
        {
            instances.Add(this);
            ChirrFriendOrb.befriendedBodySpecial += BefriendedBodySpecial;
        }
        
        private void BefriendedBodySpecial(ChirrFriendTracker tracker, CharacterBody body)
        {
            if (body.baseNameToken != RoR2Content.BodyPrefabs.NullifierBody.baseNameToken) return;

            chirrFriendTracker = tracker;
            SS2Log.Debug("befriended void reaver body !!");
            hurtBox.enabled = false;
            Animator reaverAnimator = gameObject.GetComponent<Animator>();
            reaverAnimator.runtimeAnimatorController = SS2Assets.LoadAsset<RuntimeAnimatorController>("ReaverFreedom", SS2Bundle.Chirr);
            
            Util.PlaySound("Play_nullifier_death_vortex_loop", gameObject);
            EffectManager.SimpleEffect(SS2Assets.LoadAsset<GameObject>("ReaverFreedomPreExplosion", SS2Bundle.Chirr), capsuleObject.transform.position, Util.QuaternionSafeLookRotation(Vector3.up), transmit: false);

            freedom = true;
        }

        public void FixedUpdate()
        {
            if (!freedom) return;
            
            timer += Time.fixedDeltaTime;
            if (timer < 3f) return;
            freedom = false;
            
            EffectManager.SpawnEffect(EffectCatalog.FindEffectIndex("NullifierDeathBombExplosion"), new EffectData()
            {
                origin = gameObject.transform.position,
            }, false);
            
            Util.PlaySound("Stop_nullifier_death_vortex_loop", gameObject);
            
            gameObject.transform.parent.gameObject.SetActive(false);

            if (!chirrFriendTracker.characterBody.master.TryGetComponent(out BefriendLockedReaverMission missionController))
            {
                missionController = chirrFriendTracker.characterBody.master.gameObject.AddComponent<BefriendLockedReaverMission>();
            }
            missionController.FreedomSpawn(gameObject.transform.position, "NullifierAllyMaster");
            
            EffectManager.SimpleEffect(SS2Assets.LoadAsset<GameObject>("ShopkeeperKickFromShopExplosion", SS2Bundle.Chirr), base.transform.position, Util.QuaternionSafeLookRotation(Vector3.up), transmit: false);
        }

        public void OnDisable()
        {
            instances.Remove(this);
            ChirrFriendOrb.befriendedBodySpecial -= BefriendedBodySpecial;
        }
    }
}