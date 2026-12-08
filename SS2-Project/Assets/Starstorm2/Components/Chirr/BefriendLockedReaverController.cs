using System;
using RoR2;
using SS2;
using UnityEngine;
using UnityEngine.Networking;

namespace Starstorm2.Components.Chirr
{
    public class BefriendLockedReaverController : MonoBehaviour
    {
        public HurtBox hurtBox;
        public CharacterBody dummyBody;
        public CapsuleCollider capsuleCollider;
        
        public void OnEnable()
        {
            capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
            capsuleCollider.radius = 0.5f;
            
            GameObject lockedReaverDummy = GameObject.Find("BefriendLockedReaver");
            if (!lockedReaverDummy && NetworkServer.active)
            {
                lockedReaverDummy = Instantiate(RoR2Content.BodyPrefabs.NullifierBody.gameObject);
                dummyBody = lockedReaverDummy.GetComponent<CharacterBody>();
                Destroy(lockedReaverDummy.GetComponent<KinematicCharacterController.KinematicCharacterMotor>());
                lockedReaverDummy.transform.position = new Vector3(lockedReaverDummy.transform.position.x, lockedReaverDummy.transform.position.y - 500000, lockedReaverDummy.transform.position.z);
                lockedReaverDummy.GetComponent<CharacterMotor>().enabled = false;
                Destroy(lockedReaverDummy.GetComponent<CharacterDeathBehavior>());
                lockedReaverDummy.name = "BefriendLockedReaver"; 
                NetworkServer.Spawn(lockedReaverDummy);
            }
            else if(!lockedReaverDummy)
            {
                SS2Log.Error("couldnt find lockedreaverdummy");
                return;
            }
            
            hurtBox = gameObject.AddComponent<HurtBox>();
            hurtBox.healthComponent = dummyBody.healthComponent;
            
            CharacterBody.BodyFlags bodyFlags = dummyBody.bodyFlags;
            bodyFlags |= CharacterBody.BodyFlags.Buddha;
        }
    }
}