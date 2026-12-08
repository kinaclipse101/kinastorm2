using System.Collections.Generic;
using RoR2;
using RoR2.Achievements;
using SS2.Components;

namespace SS2.Unlocks.Chirr
{
    public sealed class ChirrAngelAchievement : BaseAchievement
    {
        private List<BodyIndex> befriendedIndexes = new();
        
        public override void OnInstall()
        {
            base.OnInstall();
            ChirrFriendOrb.ConvertBehavior.Befriend += BefriendedBody;
            localUser.onMasterChanged += LocalUserOnonMasterChanged;
        }

        private void LocalUserOnonMasterChanged()
        {
            befriendedIndexes.Clear();
        }

        private void BefriendedBody(ChirrFriendOrb.ConvertBehavior convertBehavior, CharacterBody friendBody)
        {
            if (convertBehavior.chirrFriendTracker.characterBody != localUser.cachedBody) return;

            if (!befriendedIndexes.Contains(friendBody.bodyIndex))
                befriendedIndexes.Add(friendBody.bodyIndex);
            
            if(befriendedIndexes.Count >= 20)
                Grant();
        }

        public override void OnUninstall()
        {
            base.OnUninstall();
            ChirrFriendOrb.ConvertBehavior.Befriend -= BefriendedBody;
            localUser.onMasterChanged -= LocalUserOnonMasterChanged;
        }

        public override BodyIndex LookUpRequiredBodyIndex()
        {
            return BodyCatalog.FindBodyIndex("ChirrBody");
        }
    }   
}