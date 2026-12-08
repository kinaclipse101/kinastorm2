using System;
using Rewired.ComponentControls.Effects;
using RoR2;
using RoR2.CharacterAI;
using SS2;
using SS2.Components;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace Starstorm2.Components.Chirr
{
    public class BefriendAltarController : MonoBehaviour
    {
        public GameObject altarCenter;
        public CharacterBody body;
        public CharacterMaster master;
        public ChirrFriendTracker chirrTracker;
        public bool active;
        public float timer;
        private RotateAroundAxis lightRotater;
        private Light light;
        public static Action<CharacterBody> grant;
                
        public void OnEnable()
        {
            altarCenter = gameObject.transform.parent.gameObject;
            body = GetComponent<CharacterBody>();
            lightRotater = transform.Find("ModelBase/LightSpinner").gameObject.GetComponent<RotateAroundAxis>();
            light = transform.Find("ModelBase/LightSpinner/LightSpinner/Point Light").gameObject.GetComponent<Light>();
            light.gameObject.GetComponent<FlickerLight>().enabled = false;
            GameObject masterObj = Instantiate(Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Beetle/BeetleMaster.prefab").WaitForCompletion());
            
            master = masterObj.GetComponent<CharacterMaster>();
            master.bodyPrefab = body.gameObject;
            master.teamIndex = TeamIndex.Player;
            
            if(NetworkServer.active)
                NetworkServer.Spawn(masterObj);
        }

        public void Befriend()
        {
            body.teamComponent.teamIndex = TeamIndex.Player;
            body.bodyFlags -= CharacterBody.BodyFlags.Masterless;
            
            master.bodyInstanceObject = body.gameObject;
            body.masterObject = master.gameObject;
            body._master = master;
            
            master.bodyPrefab = RoR2Content.BodyPrefabs.AltarSkeletonBody.gameObject;
            master.bodyInstanceObject = body.gameObject;
            foreach (var ai in master.aiComponents)
            {
                Destroy(ai); // kill all ai ,,. sam altman ,..,
            }
            master.aiComponents = new BaseAI[0];
            
            Util.PlaySound("Play_item_lunar_use_utilityReplacement_start", altarCenter);
            active = true;

            if (!NetworkServer.active) return;
            
            Chat.SendBroadcastChat(new Chat.SimpleChatMessage { baseToken = "SS2_ACHIEVEMENT_CHIRR_DEMON_FOREVERMORE" });
            master.minionOwnership.SetOwner(chirrTracker.characterBody.master);
            master.inventory.GiveItemPermanent(SS2Content.Items.ChirrFriendHelper);
        }

        public void Update()
        {
            if(!active) return;
            
            timer += Time.deltaTime;
            light.intensity += Time.deltaTime * 30;
            light.range += Time.deltaTime * 30;
            lightRotater.slowRotationSpeed += Time.deltaTime * 60;
            
            if (timer > 1.5f)
            {
                master.TrueKill();
            }
        }

        public void OnDisable()
        {
            Util.PlaySound("Play_elite_haunt_spawn", altarCenter);
            Util.PlaySound("Play_item_lunar_use_utilityReplacement_end", altarCenter);
            grant.Invoke(chirrTracker.characterBody);
        }
    }
}