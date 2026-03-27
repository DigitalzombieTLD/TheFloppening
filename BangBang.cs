using System;
using MelonLoader;
using Harmony;
using UnityEngine;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using Il2Cpp;
using AudioMgr;

namespace TheFloppening
{
	public static class BangBang
	{	
		public static void DoBang(GameObject targetObject)
		{
			GameObject explosion = GameObject.Instantiate(TheFloppeningMain.smallExplosionPrefab, targetObject.transform.position, Quaternion.identity);
			explosion.transform.localScale = Settings.explosiveScale;


            Shot tempShop = AudioMaster.CreateShot(explosion, TheFloppeningMain.flareAudioSetting);
			tempShop.PlayOneshot(TheFloppeningMain.flareExplosionClipManager.GetClip(TheFloppeningMain.explosionClipNames[UnityEngine.Random.Range(0, 8)]));


            Vector3 explosionPos = explosion.transform.position;
            Collider[] colliders = Physics.OverlapSphere(explosionPos, Settings.options.flareExplosiveRadius);
            foreach (Collider hit in colliders)
            {
                Rigidbody rb = hit.GetComponent<Rigidbody>();

                if (rb != null)
                {
                    MelonLogger.Msg("found boom: " +  rb.gameObject.name);
                    rb.AddExplosionForce(Settings.options.flareExplosiveYield, explosionPos, Settings.options.flareExplosiveRadius, 3.0F);
                }
            }
        }		
	}
}