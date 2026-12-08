using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2;
using RoR2.Achievements;
using UnityEngine.SceneManagement;
using UnityEngine;
using MSU;
using SS2.Components;
using Starstorm2.Components.Chirr;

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
            private GameObject lockedReaver1;
            private GameObject lockedReaver2;
            
            public override void OnInstall()
            {
                base.OnInstall();
                Stage.onServerStageBegin += StageOnServerStageBegin;
            }

            private void StageOnServerStageBegin(Stage stage)
            {
                if (stage.sceneDef.baseSceneName != "bazaar") return;
                foreach (var pcmc in PlayerCharacterMasterController.instances)
                {
                    if (pcmc.master.GetComponent<BefriendLockedReaverMission>() != null)
                        return;
                }
                
                lockedReaver1 = GameObject.Find("HOLDER: Starting Cave/HOLDER: Arena Entrance/LockedNullifier/mdlNullifier");
                if (lockedReaver1)
                {
                    BefriendLockedReaverController controller = lockedReaver1.AddComponent<BefriendLockedReaverController>();
                    controller.reaverName = "LockedReaverDummy0";
                    controller.Run();
                }
                
                lockedReaver2 = GameObject.Find("HOLDER: Starting Cave/HOLDER: Arena Entrance/LockedNullifier (3)/mdlNullifier");
                if(lockedReaver2)
                {
                    BefriendLockedReaverController controller = lockedReaver2.AddComponent<BefriendLockedReaverController>();
                    controller.reaverName = "LockedReaverDummy1";
                    controller.Run();
                }
                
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