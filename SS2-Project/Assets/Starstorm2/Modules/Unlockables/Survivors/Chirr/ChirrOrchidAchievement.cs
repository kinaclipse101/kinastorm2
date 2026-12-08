using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2;
using RoR2.Achievements;
using UnityEngine.SceneManagement;
using UnityEngine;
using MSU;
namespace SS2.Unlocks.Chirr
{
    public sealed class ChirrOrchidAchievement : BaseAchievement
    {
        public override void OnInstall()
        {
            base.OnInstall();
        }
        
        public override BodyIndex LookUpRequiredBodyIndex()
        {
            return BodyCatalog.FindBodyIndex("ChirrBody");
        }
        
        private class ChirrOrchidServerAchievement : BaseServerAchievement
        {
            public override void OnInstall()
            {
                base.OnInstall();
            }
            
            public override void OnUninstall()
            {
                base.OnUninstall();
            }
        }
    }   
}