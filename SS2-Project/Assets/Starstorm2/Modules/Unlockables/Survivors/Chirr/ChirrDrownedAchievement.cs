using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2;
using RoR2.Achievements;
using UnityEngine.SceneManagement;
using UnityEngine;
using MSU;
using R2API;
using RoR2.ContentManagement;
using RoR2.Projectile;
using SS2.Components;
using Starstorm2.Components.Chirr;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using Object = UnityEngine.Object;

namespace SS2.Unlocks.Chirr
{
    public sealed class ChirrDrownedAchievement : BaseAchievement
    {
        public override void OnInstall()
        {
            base.OnInstall();
            BefriendLockedReaverMission.grant += Grant;
            Run.onClientGameOverGlobal += OnClientGameOverGlobal;
        }

        private void Grant(CharacterMaster master)
        {
            if(localUser.cachedMaster == master)
                Grant();
        }
        
        private void OnClientGameOverGlobal(Run run, RunReport runReport)
        {
            if ((bool)runReport.gameEnding && runReport.gameEnding.cachedName == "MainEnding")
            {
                if(localUser.cachedMaster?.GetComponent<BefriendLockedReaverMission>())
                    Grant();
            }
        }

        public override void OnUninstall()
        {
            base.OnUninstall();
            BefriendLockedReaverMission.grant -= Grant;
            Run.onClientGameOverGlobal -= OnClientGameOverGlobal;
        }

        public override void OnBodyRequirementMet()
        {
            base.OnBodyRequirementMet();
            base.SetServerTracked(true);
        }
        public override void OnBodyRequirementBroken()
        {
            base.OnBodyRequirementBroken();
            base.SetServerTracked(false);
        }
        
        public override BodyIndex LookUpRequiredBodyIndex()
        {
            return BodyCatalog.FindBodyIndex("ChirrBody");
        }
        
        private class ChirrDrownedServerAchievement : BaseServerAchievement
        {
            public override void OnInstall()
            {
                base.OnInstall();
                Stage.onServerStageBegin += StageOnServerStageBegin;
            }

            private void StageOnServerStageBegin(Stage stage)
            {
                if (stage.sceneDef.baseSceneName != "bazaar") return;
                if (BefriendLockedReaverNetwork.instance) return;
                
                GameObject networkReaver = Object.Instantiate(SS2Assets.LoadAsset<GameObject>("NetworkReaverUnlock", SS2Bundle.Chirr));
                NetworkServer.Spawn(networkReaver);
                
                foreach (var pcmc in PlayerCharacterMasterController.instances)
                {
                    if (pcmc.master.GetComponent<BefriendLockedReaverMission>() != null)
                        return;
                }
                
                NetworkServer.Spawn(Object.Instantiate(lockedReaverDummyPrefab));
                NetworkServer.Spawn(Object.Instantiate(lockedReaverDummy2Prefab));
            }

            public override void OnUninstall()
            {
                base.OnUninstall();
                Stage.onServerStageBegin -= StageOnServerStageBegin;
            }
        }
        
        public static RuntimeAnimatorController reaverFreedom;
        public static PickupDropTable rewardDropTable;
        public static GameObject lockedReaverDummyPrefab;
        public static GameObject lockedReaverDummy2Prefab;
        public static GameObject shedDeathProjectilePrefab;

        public static void SetupAchievementPrefabs(ContentPack contentPack)
        {
            SS2Log.Debug("running prefab setup on achiveemnt ,.");
            reaverFreedom = SS2Assets.LoadAsset<RuntimeAnimatorController>("ReaverFreedom", SS2Bundle.Chirr);

            Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Nullifier/NullifierDeathBombProjectile.prefab").Completed += handle =>
            {
                shedDeathProjectilePrefab = handle.Result.InstantiateClone("DeathBombExplosionSmall", true);
                shedDeathProjectilePrefab.transform.localScale *= 0.4f;
                shedDeathProjectilePrefab.GetComponent<ProjectileImpactExplosion>().blastRadius *= 0.4f;
                var controller = shedDeathProjectilePrefab.GetComponent<ProjectileController>();
                Addressables.LoadAssetAsync<GameObject>(controller.ghostPrefabAddress.AssetGUID).Completed += handleGhost =>
                    {
                        controller.ghostPrefab = handleGhost.Result.InstantiateClone("DeathBombExplosionGhostSmall", true);
                        controller.ghostPrefab.transform.localScale *= 0.4f;
                        controller.ghostPrefabAddress = new AssetReferenceGameObject(string.Empty);
                    };
                
                contentPack.projectilePrefabs.Add(new[] { shedDeathProjectilePrefab });
            };

            Addressables.LoadAssetAsync<PickupDropTable>("RoR2/DLC1/TreasureCacheVoid/dtVoidLockbox.asset").Completed += handle =>
            {
                rewardDropTable = handle.Result;
            };
            
            Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Nullifier/NullifierBody.prefab").Completed += handle =>
            {
                lockedReaverDummyPrefab = handle.Result.InstantiateClone("dummyReaver", true);
                NewFunction(lockedReaverDummyPrefab, "HOLDER: Starting Cave/HOLDER: Arena Entrance/LockedNullifier/mdlNullifier");
                
                lockedReaverDummy2Prefab = handle.Result.InstantiateClone("dummyReaver2", true);
                NewFunction(lockedReaverDummy2Prefab, "HOLDER: Starting Cave/HOLDER: Arena Entrance/LockedNullifier (3)/mdlNullifier");
                
                contentPack.networkedObjectPrefabs.Add(new[] { lockedReaverDummyPrefab, lockedReaverDummy2Prefab });
            };

            void NewFunction(GameObject prefab, string path)
            {
                CharacterBody dummyBody = prefab.GetComponent<CharacterBody>();
                dummyBody.bodyFlags = CharacterBody.BodyFlags.Buddha;
                dummyBody.AddModdedBodyFlag(BefriendLockedReaverController.achievementBefriendFlag);
                Object.Destroy(prefab.GetComponent<CharacterDeathBehavior>());
                Object.Destroy(prefab.GetComponent<KinematicCharacterController.KinematicCharacterMotor>());
                Object.Destroy(prefab.GetComponent<CharacterMotor>());
                var controller = prefab.AddComponent<BefriendLockedReaverController>();
                controller.pathTarget = path;
                
                GameObject capsuleObject = new GameObject("chirrIndicatorGrabber");
                capsuleObject.transform.SetParent(prefab.transform, false);
                capsuleObject.transform.localPosition = new Vector3(0f, 5f, 0f);
            
                var capsuleCollider = capsuleObject.AddComponent<CapsuleCollider>();
                capsuleCollider.radius = 2.72f;
                capsuleCollider.height = 2.72f;
            
                var hurtBox = capsuleObject.AddComponent<HurtBox>();
                hurtBox.healthComponent = dummyBody.healthComponent;
                hurtBox.isBullseye = true;
                hurtBox.teamIndex = TeamIndex.Monster;
                hurtBox.enabled = false;
                hurtBox.enabled = true; // rerun onenabled .,. ,doesnt work otherwise <3 ,,.
                
                controller.capsuleCollider = capsuleCollider;
                controller.capsuleObject = capsuleObject;
                controller.hurtBox = hurtBox;
            }
        }
    }   
}