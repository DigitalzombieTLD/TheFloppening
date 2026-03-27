using MelonLoader;
using UnityEngine;
using Il2CppInterop;
using Il2CppInterop.Runtime.Injection; 
using System.Collections;
using Il2Cpp;

namespace TheFloppening
{
    [HarmonyLib.HarmonyPatch(typeof(BaseAi), "Start")]
    public class WolfRigPatch
    {
        public static void Postfix(ref BaseAi __instance)
        {
            //MelonLogger.Msg("WolfRigPatch");

            if(__instance.m_AiWolf)
            {
                Ragdoll newRagdoll = __instance.gameObject.AddComponent<Ragdoll>();
                newRagdoll.SetupRagdoll(__instance, RagdollType.Wolf);

                


            }
        }
    }
}