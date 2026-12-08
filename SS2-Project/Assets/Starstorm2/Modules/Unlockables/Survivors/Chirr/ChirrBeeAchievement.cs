using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2;
using RoR2.Achievements;
using UnityEngine.SceneManagement;
using UnityEngine;
using MSU;
using MinionOwnership = On.RoR2.MinionOwnership;

namespace SS2.Unlocks.Chirr
{
    public sealed class ChirrBeeAchievement : BaseAchievement
    {
        public override void OnInstall()
        {
            base.OnInstall();
            localUser.onBodyChanged += LocalUserOnonMasterChanged;
        }
        
        public override void OnUninstall()
        {
            base.OnInstall();
            localUser.onBodyChanged -= LocalUserOnonMasterChanged;
        }

        private void LocalUserOnonMasterChanged()
        {
            SS2Log.Debug(("bee 2"));
            if(meetsBodyRequirement)
                localUser.cachedMaster.minionOwnership.onMinionDiscovered += MinionOwnershipOnonMinionDiscovered;
            else
                localUser.cachedMaster.minionOwnership.onMinionDiscovered -= MinionOwnershipOnonMinionDiscovered;
            
        }

        private void MinionOwnershipOnonMinionDiscovered(CharacterMaster obj)
        {
            if(localUser.cachedBody.GetMinionBodies().Length >= 30) 
                Grant();
        }
        
        public override BodyIndex LookUpRequiredBodyIndex()
        {
            return BodyCatalog.FindBodyIndex("ChirrBody");
        }
    }   
}