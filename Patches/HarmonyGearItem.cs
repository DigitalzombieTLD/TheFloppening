using MelonLoader;
using UnityEngine;
using Il2CppInterop;
using Il2CppInterop.Runtime.Injection; 
using System.Collections;
using Il2Cpp;

namespace TheFloppening
{
    [HarmonyLib.HarmonyPatch(typeof(Utils), "SetIsKinematic")]
    public class GearItemPatch1
    {
        public static void Prefix(ref Utils __instance, ref Rigidbody rb, ref bool enable)
        {
            if (!rb.name.Contains("Ammo") && !rb.name.Contains("Bullet"))
            {
                enable = false;
            }
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(GearItem), "Awake")]
    public class GearItemPatch
    {
        public static void Postfix(ref GearItem __instance)
        {
            if (!__instance.name.Contains("Ammo") && !__instance.name.Contains("Bullet"))
            {
                Rigidbody rb = __instance.gameObject.GetComponent<Rigidbody>();

                if (!rb)
                {
                    rb = __instance.gameObject.AddComponent<Rigidbody>();


                }

                rb.isKinematic = false;
                rb.useGravity = true;
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            }           
        }
    }
}