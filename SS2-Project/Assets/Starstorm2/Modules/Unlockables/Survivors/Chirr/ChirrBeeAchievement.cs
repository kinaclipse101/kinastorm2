using RoR2;
using RoR2.Achievements;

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