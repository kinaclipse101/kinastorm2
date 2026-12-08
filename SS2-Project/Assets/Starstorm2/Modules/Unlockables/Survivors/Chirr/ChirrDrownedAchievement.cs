using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2;
using RoR2.Achievements;
using UnityEngine.SceneManagement;
using UnityEngine;
using MSU;
using Starstorm2.Components.Chirr;

namespace SS2.Unlocks.Chirr
{
    public sealed class ChirrDrownedAchievement : BaseAchievement
    {
        public override void OnInstall()
        {
            base.OnInstall();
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
                
                GameObject lockedReaver1 = GameObject.Find("HOLDER: Starting Cave/HOLDER: Arena Entrance/LockedNullifier");
                if(lockedReaver1)
                    lockedReaver1.AddComponent<BefriendLockedReaverController>();
                
                GameObject lockedReaver2 = GameObject.Find("HOLDER: Starting Cave/HOLDER: Arena Entrance/LockedNullifier (3)");
                if(lockedReaver2)
                    lockedReaver2.AddComponent<BefriendLockedReaverController>();
                
                //didd i think there were only two reavers when writing the achievement and didnt want to change it ?? whatttttt noooooo ..,.,
                GameObject lockedReaver3 = GameObject.Find("HOLDER: Starting Cave/HOLDER: Arena Entrance/LockedNullifier (2)");
                if(lockedReaver3)
                    lockedReaver3.SetActive(false);
                GameObject lockedReaver4 = GameObject.Find("HOLDER: Starting Cave/HOLDER: Arena Entrance/LockedNullifier (4)");
                if(lockedReaver4)
                    lockedReaver4.SetActive(false);
            }

            public override void OnUninstall()
            {
                base.OnUninstall();
                Stage.onServerStageBegin -= StageOnServerStageBegin;
            }
        }
    }   
}