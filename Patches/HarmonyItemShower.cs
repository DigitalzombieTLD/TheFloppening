using MelonLoader;
using UnityEngine;
using Il2CppInterop;
using Il2CppInterop.Runtime.Injection; 
using System.Collections;
using Il2Cpp;

namespace TheFloppening
{
    [HarmonyLib.HarmonyPatch(typeof(vp_FPSCamera), "Awake")]
    public class vp_FPSCameraPatch
    {
        public static void Postfix(ref vp_FPSCamera __instance)
        {
            //MelonLogger.Msg("WolfRigPatch");

            TheFloppeningMain.showerItemSpawnpoint = new GameObject("ShowerSpawn");
            TheFloppeningMain.showerItemSpawnpoint.transform.parent = __instance.gameObject.transform;

            TheFloppeningMain.showerItemSpawnpoint.transform.localPosition = new Vector3(0,0,3);
        }
    }
}