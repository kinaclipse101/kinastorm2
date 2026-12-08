using RoR2;
using RoR2.Orbs;
using SS2.Modules;
using Starstorm2.Components.Chirr;
using UnityEngine;
namespace SS2.Components
{
    public class ChirrFriendOrb : GenericDamageOrb
    {
        public ChirrFriendTracker tracker;
        public float buffDuration = 8f;
        public float convertHealthFraction = 0.5f;

        public override GameObject GetOrbEffect()
        {
            return SkinSpecificOverrides.GetSkinName(tracker.characterBody) switch
            {
                "SS2_SKIN_CHIRR_ISOPOD" => SS2Assets.LoadAsset<GameObject>("BefriendOrbEffectIsopod", SS2Bundle.Chirr),
                "SS2_SKIN_CHIRR_ANGEL" => SS2Assets.LoadAsset<GameObject>("BefriendOrbEffectAngel", SS2Bundle.Chirr),
                _ => SS2Assets.LoadAsset<GameObject>("BefriendOrbEffectIsopod", SS2Bundle.Chirr)
            };
        }

        public override void OnArrival()
        {
            base.OnArrival();
            if (!this.target) return;

            if(this.tracker && this.tracker.friendOwnership)
            {
                // since the altar skeleton isnt spawned like a normal body its bodyindex is none .,., fucked upp ,.,.
                if (target.healthComponent.body.baseNameToken == RoR2Content.BodyPrefabs.AltarSkeletonBody.baseNameToken)
                {
                    BefriendAltarController bac = target.healthComponent.body.gameObject.AddComponent<BefriendAltarController>();
                    bac.chirrTracker = tracker;
                    bac.Befriend();
                    return;
                }
                
                ConvertBehavior convertBehavior = this.target.healthComponent.gameObject.GetComponent<ConvertBehavior>();
                if(!convertBehavior) convertBehavior = this.target.healthComponent.gameObject.AddComponent<ConvertBehavior>();
                convertBehavior.lifetime = this.buffDuration;
                convertBehavior.convertHealthFraction = this.convertHealthFraction;

                convertBehavior.chirrFriendTracker = this.tracker;

                var inflictDotInfo = new InflictDotInfo
                {
                    victimObject = target.healthComponent.gameObject,
                    attackerObject = attacker,
                    dotIndex = Survivors.Chirr.ConvertDotIndex,
                    duration = buffDuration,
                    damageMultiplier = 1.0f,
                };
                DotController.InflictDot(ref inflictDotInfo);
            }
        }

        public class ConvertBehavior : MonoBehaviour, IOnTakeDamageServerReceiver
        {
            public ChirrFriendTracker chirrFriendTracker;
            public CharacterBody body;
            public float convertHealthFraction = 0.5f;
            public float lifetime;
            private float stopwatch;
            private void OnEnable()
            {
                HealthComponent h = base.GetComponent<HealthComponent>();
                this.body = h.body;
                h.AddOnTakeDamageServerReceiver(this);
            }
            private void OnDisable()
            {
                body.healthComponent.RemoveOnTakeDamageServerReceiver(this);
            }
            private void FixedUpdate()
            {
                this.stopwatch += Time.fixedDeltaTime;
                if (this.stopwatch >= lifetime || !body.HasBuff(SS2Content.Buffs.BuffChirrConvert)) Destroy(this);
            }
            public void OnTakeDamageServer(DamageReport damageReport)
            {
                // MIND CONTROLLING PLAYER WOULD BE FUNNY.... but alas...
                if(damageReport.victimBody != null && damageReport.victimBody.HasBuff(SS2Content.Buffs.BuffChirrConvert) && !damageReport.victimBody.isPlayerControlled && damageReport.victimBody.healthComponent.combinedHealthFraction < convertHealthFraction)
                {
                    if (chirrFriendTracker && chirrFriendTracker.friendOwnership)
                    {
                        chirrFriendTracker.friendOwnership.AddFriend(damageReport.victimMaster);
                        Destroy(this);
                    }
                }
            }
        }
    }
}
