using System;
using MelonLoader;
using Harmony;
using UnityEngine;

using System.Collections;
using System.IO;
using System.Collections.Generic;
using Il2Cpp;

namespace TheFloppening
{	
	[HarmonyLib.HarmonyPatch(typeof(FlareGunRoundItem), "FallFree")]
	public class FlarePatcher
	{
		public static void Postfix(ref FlareGunRoundItem __instance)
		{
			BangBang.DoBang(__instance.gameObject);
		}
	}

	[HarmonyLib.HarmonyPatch(typeof(FlareGunRoundItem), "OnCollisionEnter")]
	public class FlarePatcher2
	{
		private static void Postfix(ref FlareGunRoundItem __instance, ref Collision collision)
		{
            BangBang.DoBang(__instance.gameObject);
			GameObject.Destroy(__instance.gameObject);
        }
	}

    [HarmonyLib.HarmonyPatch(typeof(FirstPersonWeapon), "EnableRenderable")]
    public class EnableRenderablePatch
    {
        private static void Postfix(ref FirstPersonWeapon __instance, ref bool enabled)
        {
            if(__instance.gameObject.name.Contains("FPH_FlareGun"))
			{
				Transform thumperTransform = __instance.gameObject.transform.Find("FPHAnd_FlareGun_rig/GAME_DATA/FPH_FlareGun_Origin/FPH_FlareGun_Offset/Thumper");
               
				GameObject thumperObject;

				GameObject vanillaMeshObjects = __instance.gameObject.transform.Find("FPHAnd_FlareGun_rig/GAME_DATA/mesh").gameObject;


                if (thumperTransform == null)
				{
                    thumperObject = GameObject.Instantiate(TheFloppeningMain.thumperPrefab);
					thumperObject.name = "Thumper";

                    thumperObject.transform.parent = __instance.gameObject.transform.Find("FPHAnd_FlareGun_rig/GAME_DATA/FPH_FlareGun_Origin/FPH_FlareGun_Offset");
                   
                    thumperObject.transform.localPosition = new Vector3(0, 0, 0);
                    thumperObject.transform.localRotation = Quaternion.identity;
                }			
				else
				{
                    thumperObject = thumperTransform.gameObject;
                }

				if(enabled)
				{
                    vanillaMeshObjects.SetActive(false);
                    thumperObject.SetActive(true);
                }
				else
				{
                    thumperObject.SetActive(false);					
				}

			}

        }
    }
}