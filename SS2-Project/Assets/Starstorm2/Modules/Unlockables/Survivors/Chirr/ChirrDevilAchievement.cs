using System.Linq;
using RoR2;
using RoR2.Achievements;
using UnityEngine;
using SS2.Components;
using Starstorm2.Components.Chirr;

namespace SS2.Unlocks.Chirr
{
    public sealed class ChirrDevilAchievement : BaseAchievement
    {
        public static bool active;
        
        public override void OnInstall()
        {
            base.OnInstall();
            active = true;
            BefriendAltarController.grant += ListenForAltarDeath;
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

        private void ListenForAltarDeath(CharacterBody characterBody)
        {
            if(localUser.cachedBody == characterBody)
                Grant();
        }

        public override void OnUninstall()
        {
            base.OnUninstall();
            active = false;
            BefriendAltarController.grant -= ListenForAltarDeath;
        }
        
        public override BodyIndex LookUpRequiredBodyIndex()
        {
            return BodyCatalog.FindBodyIndex("ChirrBody");
        }
        
        private class ChirrDevilServerAchievement : BaseServerAchievement
        {
            public override void OnInstall()
            {
                base.OnInstall();
                Stage.onServerStageBegin += StageOnServerStageBegin;
                ChirrFriendOrb.FriendOrbLand += befriendedBody;
            }

            private void StageOnServerStageBegin(Stage stage)
            {
                if (stage.sceneDef.baseSceneName != "foggyswamp") return;

                GameObject skeletonObject = GameObject.Find("HOLDER: Hidden Altar Stuff/AltarCenter/AltarSkeletonBody");
                skeletonObject.GetComponent<GameObjectUnlockableFilter>().active = false;
                skeletonObject.SetActive(true);
            }
            
            private void befriendedBody(ChirrFriendTracker tracker, CharacterBody body)
            {
                if (body.baseNameToken != RoR2Content.BodyPrefabs.AltarSkeletonBody.baseNameToken) return;
            
                BefriendAltarController bac = body.gameObject.AddComponent<BefriendAltarController>();
                bac.chirrTracker = tracker;
                bac.Befriend();
            }

            public override void OnUninstall()
            {
                base.OnUninstall();
                Stage.onServerStageBegin -= StageOnServerStageBegin;
                ChirrFriendOrb.FriendOrbLand -= befriendedBody;
            }
        }
        
        public static HurtBox SearchForSkeletonAltar(Ray aimRay, BullseyeSearch bullseyeSearch)
        {
            TeamMask filter = TeamMask.none;
            filter.AddTeam(TeamIndex.Neutral);
            bullseyeSearch.teamMaskFilter = filter;
            bullseyeSearch.filterByLoS = true;
            bullseyeSearch.searchOrigin = aimRay.origin;
            bullseyeSearch.searchDirection = aimRay.direction;
            bullseyeSearch.sortMode = BullseyeSearch.SortMode.Angle;
            bullseyeSearch.maxDistanceFilter = 70;
            bullseyeSearch.maxAngleFilter = 75;
            bullseyeSearch.RefreshCandidates();
            HurtBox[] hurtBoxes = bullseyeSearch.GetResults().ToArray();
            foreach(HurtBox hurtBox in hurtBoxes)
            {
                if(hurtBox.healthComponent.body.baseNameToken != "ALTARSKELETON_BODY_NAME") continue;

                return hurtBox;
            }

            return null;
        }
    }   
}