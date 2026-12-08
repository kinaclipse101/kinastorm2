using System;
using System.Collections.Generic;
using HG;
using RoR2;
using RoR2.UI;
using SS2;
using SS2.Components;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using HealthComponent = On.RoR2.HealthComponent;
using Object = UnityEngine.Object;
using VoidStageMissionController = On.RoR2.VoidStageMissionController;

namespace Starstorm2.Components.Chirr
{
    //add mission objective 
    //enter the deep void or escape the moon
    public class BefriendLockedReaverMission : MonoBehaviour
    {
        public CharacterMaster chirrMaster;
        public ChirrFriendController chirrFriendController;
        public List<CharacterMaster> friends = new();
        public Action<bool> winState;
        public static Action<CharacterMaster> grant;
        
        public void OnEnable()
        {
            chirrMaster = GetComponent<CharacterMaster>();
            chirrFriendController = GetComponent<ChirrFriendController>();
            
            chirrFriendController.OnFriendAdded += OnFriendAdded;
            Inventory.onServerItemGiven += ShareNewItem;
            ObjectivePanelController.collectObjectiveSources += OnCollectObjectiveSources;
            On.RoR2.VoidStageMissionController.OnBatteryActivated += VoidStageMissionControllerOnOnBatteryActivated;
            On.RoR2.HealthComponent.TakeDamageProcess += HealthComponentOnTakeDamageProcess;
            
            if(chirrFriendController.currentFriend.master.AsValidOrNull())
                chirrFriendController.RemoveFriend(chirrFriendController.currentFriend.master);
        }

        private void HealthComponentOnTakeDamageProcess(HealthComponent.orig_TakeDamageProcess orig, RoR2.HealthComponent self, DamageInfo damageinfo)
        {
            if (self.body?.AsValidOrNull()?.master?.AsValidOrNull() && friends.Contains(self.body.master))
            {
                if (damageinfo.damageType.damageTypeExtended == DamageTypeExtended.DamageField)
                {
                    damageinfo.rejected = true;
                }
            }
            
            orig(self, damageinfo);
        }

        private void VoidStageMissionControllerOnOnBatteryActivated(VoidStageMissionController.orig_OnBatteryActivated orig, RoR2.VoidStageMissionController self)
        {
            orig(self);

            SS2Log.Debug($"activated {self._numBatteriesActivated} spawned {self._numBatteriesSpawned}");
            if (self._numBatteriesActivated < self._numBatteriesSpawned) return;

            winState?.Invoke(true);
            grant?.Invoke(chirrMaster);
            ObjectivePanelController.collectObjectiveSources -= OnCollectObjectiveSources;
            
            PickupDropTable dt = Addressables.LoadAssetAsync<PickupDropTable>("RoR2/DLC1/TreasureCacheVoid/dtVoidLockbox.asset").WaitForCompletion();
            foreach (CharacterMaster friend in friends.ToArray())
            {
                var pickup = dt.GeneratePickup(Run.instance.treasureRng);
                var position = friend.GetBody().corePosition;
                PickupDropletController.CreatePickupDroplet(new GenericPickupController.CreatePickupInfo
                {
                    pickup = pickup,
                    rotation = Quaternion.identity,
                    position = position
                }, position, Vector3.up * 40f);
                
                //do something other than killing them ,.., maybe upgrade to a void devestator ?.,,. small voidling ?.,,. small voidling .,,. :nikodurr: ,.,.
                friends.Remove(friend);
                
                //RoR2/DLC1/VoidRaidCrab/MiniVoidRaidCrabMasterBase.prefab
                CharacterMaster miniVoidling = FreedomSpawn(position, "VoidMegaCrabAllyMaster");
                miniVoidling.inventory.GiveItemPermanent(DLC4Content.Items.ReduceCharacterScale, 30);
                miniVoidling.GetBody().AddTimedBuff(RoR2Content.Buffs.HiddenInvincibility, 4f);
                
                //maybe change death behavior state to a overriden one with a lower duration /.,?.,,.
                friend.GetBody().GetComponent<CharacterDeathBehavior>().enabled = false;
                friend.TrueKill();
            }
            
            Destroy(this);
        }

        public void OnDisable()
        {
            chirrFriendController.OnFriendAdded -= OnFriendAdded;
            Inventory.onServerItemGiven -= ShareNewItem;
            ObjectivePanelController.collectObjectiveSources -= OnCollectObjectiveSources;
            On.RoR2.VoidStageMissionController.OnBatteryActivated -= VoidStageMissionControllerOnOnBatteryActivated;
            On.RoR2.HealthComponent.TakeDamageProcess -= HealthComponentOnTakeDamageProcess;
        }

        public void OnCollectObjectiveSources(CharacterMaster master, List<ObjectivePanelController.ObjectiveSourceDescriptor> objectiveSourcesList)
        {
            if(master != chirrMaster) return;
            
            var newObjective = new ObjectivePanelController.ObjectiveSourceDescriptor
            {
                master = master,
                objectiveType = typeof(ReaverObjectiveTracker),
                source = this
            };

            objectiveSourcesList.Add(newObjective);
        }

        private void OnFriendAdded(CharacterMaster newFriend)
        {
            SS2Log.Warning("new friend added abort .,,");
            FailedMission();
        }

        public CharacterMaster FreedomSpawn(Vector3 position, string masterName)
        {
            GameObject instantiatedMaster = Object.Instantiate(MasterCatalog.FindMasterPrefab(masterName));
            CharacterMaster master = instantiatedMaster.GetComponent<CharacterMaster>();
            master.teamIndex = chirrMaster.teamIndex;
            
            NetworkServer.Spawn(instantiatedMaster);
            
            var bodyPos = chirrMaster.GetBody() ? chirrMaster.GetBody().transform.position : position;
            master.Respawn(position, Quaternion.LookRotation(bodyPos - position, Vector3.up));
            AddFakeFriend(master);
            return master;
        }


        private void AddFakeFriend(CharacterMaster master)
        {
            friends.Add(master);
            master.minionOwnership.SetOwner(chirrMaster);			
            master.onBodyDeath.AddListener(FakeFriendDeath);
            master.inventory.AddItemsFrom(chirrMaster.inventory, chirrFriendController.ItemFilter);
            master.inventory.ResetItemPermanent(RoR2Content.Items.UseAmbientLevel);
            master.inventory.GiveItemPermanent(SS2Content.Items.ChirrFriendHelper);
            master.inventory.GiveItemPermanent(SS2Content.Items.FlowerTurret);
            master.onBodyStart += body =>
            {
                body.bodyFlags |= CharacterBody.BodyFlags.ImmuneToVoidDeath;
                body.bodyFlags |= CharacterBody.BodyFlags.Void;
                body.bodyFlags |= CharacterBody.BodyFlags.ImmuneToLava;
                body.SetBuffCount(RoR2Content.Buffs.PermanentCurse.buffIndex, 40);
            };
            DontDestroyOnLoad(master);
        }
        
        private void ShareNewItem(Inventory inventory, ItemIndex itemIndex, int count)
        {
            if (inventory != chirrMaster.inventory) return;
            if (!chirrFriendController.ItemFilter(itemIndex)) return;
            
            foreach (CharacterMaster friend in friends)
            {
                friend.inventory.GiveItemPermanent(itemIndex, count);
            }
        }

        public void FakeFriendDeath()
        {
            foreach (CharacterMaster friend in friends)
            {
                if (!friend.lostBodyToDeath || !friend.IsDeadAndOutOfLivesServer()) continue;
                FailedMission();
                return;
            }
        }

        public void FailedMission()
        {
            winState?.Invoke(false);
            
            SS2Log.Warning("death totoally smdf lskmdf sd failed .,.,");
            foreach (CharacterMaster friend in friends)
            {
                friend.TrueKill();
            }
            
            Destroy(this);
        }
    }
    
    public class ReaverObjectiveTracker : ObjectivePanelController.ObjectiveTracker
    {
        public BefriendLockedReaverMission targetReaverMission;
        public bool? localWinState;
        
        public override string GenerateString()
        {
            if (localWinState != null) 
                return localWinState == true ? 
                    Language.GetString("SS2_ACHIEVEMENT_DROWNED_OBJECTIVE_COMPLETED") : 
                    Language.GetString("SS2_ACHIEVEMENT_DROWNED_OBJECTIVE_FAILED");
            
            targetReaverMission ??= owner?.currentMaster?.gameObject.GetComponent<BefriendLockedReaverMission>();
            if (targetReaverMission)
                targetReaverMission.winState += b =>
                {
                    localWinState = b;
                };

            return Language.GetString("SS2_ACHIEVEMENT_DROWNED_OBJECTIVE");
        }

        public override bool IsDirty()
        {
            return !targetReaverMission || localWinState != null;
        }
        
        public override void OnRetired()
        {
            base.OnRetired();

            if (!localWinState.HasValue)
            {
                SetState(ObjectiveState.Inactive);
            }
            else
            {
                SetState(localWinState.Value ? ObjectiveState.Completed : ObjectiveState.Failure);
            }
        }
    }
}