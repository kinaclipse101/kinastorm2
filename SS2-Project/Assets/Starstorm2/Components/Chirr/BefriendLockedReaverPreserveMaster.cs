using System;
using UnityEngine;

namespace Starstorm2.Components.Chirr
{
    public class BefriendLockedReaverPreserveMaster : MonoBehaviour
    {
        public void OnEnable()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}