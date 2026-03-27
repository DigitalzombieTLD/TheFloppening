using MelonLoader;
using UnityEngine;
using Il2CppInterop;
using Il2CppInterop.Runtime.Injection; 
using System.Collections;
using System.Reflection;
using Il2Cpp;
using AudioMgr;
using TheFloppening;
using UnityEngine.AddressableAssets;

namespace TheFloppening
{
	public class TheFloppeningMain : MelonMod
	{
        public static AssetBundle assetBundle;
        public static GameObject ragdollPrefabWolf;
        public static GameObject smallExplosionPrefab;
        public static ClipManager flareExplosionClipManager;
        public static Setting flareAudioSetting;
        public static string[] explosionClipNames = { "grenade01", "grenade02", "grenade03", "grenade04", "grenade05", "grenade06", "grenade07", "grenade08", "grenade09" };
        public static GameObject thumperPrefab;
        public static GameObject showerItemSpawnpoint;

        public static List<GearItem> showerItems;

        public override void OnInitializeMelon()
		{           
            ClassInjector.RegisterTypeInIl2Cpp<Ragdoll>();
            LoadEmbeddedAssetBundle();
            Settings.OnLoad();
        }
        

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
		{
            if(sceneName.Contains("MainMenu"))
            {
                SetupFlareAudio();
               
            }

            if (sceneName.Contains("SANDBOX"))
            {
                AddShowerItems();
            }            
        }

        public void SetupFlareAudio()
        {
            flareExplosionClipManager = AudioMaster.NewClipManager();

            foreach(string name in explosionClipNames) 
            {
                flareExplosionClipManager.LoadClipFromBundle(name, name, assetBundle);
            }


            CreateFlareAudioSetting();
        }

        public void CreateFlareAudioSetting()
        {
            flareAudioSetting = new Setting(AudioMaster.SourceType.Custom);

            flareAudioSetting.spread = 0.0f;
            flareAudioSetting.panStereo = 0.0f;
            flareAudioSetting.dopplerLevel = 0f;
            flareAudioSetting.maxDistance = 100f; // 18.0f;
            flareAudioSetting.minDistance = 1.0f;
            flareAudioSetting.pitch = 1.0f;
            flareAudioSetting.spatialBlend = 1.0f;
            flareAudioSetting.rolloffFactor = 0.8f;
            flareAudioSetting.spatialize = true;
            flareAudioSetting.rolloffMode = AudioRolloffMode.Linear;
            //_defaultSetting[AudioMaster.SourceType.SFX].rollOffCurve = stdRollOffCurve;
            flareAudioSetting.priority = 128;
            flareAudioSetting.maxVolume = 1.0f;
            flareAudioSetting.minVolume = 0.1f;

        }

        public override void OnUpdate()
		{
            if (InputManager.GetKeyDown(InputManager.m_CurrentContext, Settings.options.showerButton))
            {                
                    MelonLogger.Msg("*Spawn all the shit!*");
                SpawnObjects();
                //GameObject cubeObject = UnityEngine.Object.Instantiate(assetBundle.LoadAsset<GameObject>("MonoCube"));


            }
        }

        public void AddShowerItems()
        {
            //[Choice("Sticks", "Stones", "Cans", "Coal", "Random")]
            showerItems = new List<GearItem>();
            showerItems.Add(Addressables.LoadAssetAsync<GameObject>("GEAR_Stick").WaitForCompletion().GetComponent<GearItem>());
            showerItems.Add(Addressables.LoadAssetAsync<GameObject>("GEAR_Stone").WaitForCompletion().GetComponent<GearItem>());
            showerItems.Add(Addressables.LoadAssetAsync<GameObject>("GEAR_RecycledCan").WaitForCompletion().GetComponent<GearItem>());
            showerItems.Add(Addressables.LoadAssetAsync<GameObject>("GEAR_Coal").WaitForCompletion().GetComponent<GearItem>());
        }

        public void SpawnObjects()
        {
            MelonCoroutines.Start(SpawnObjectsRoutine());
        }

        public void RandomizeShowerPosition()
        {
            showerItemSpawnpoint.transform.localPosition = new Vector3(UnityEngine.Random.Range(-0.4f, 0.4f), UnityEngine.Random.Range(-0.4f, 0.4f), UnityEngine.Random.Range(3.8f, 4.2f));      
        }

        private IEnumerator SpawnObjectsRoutine()
        {
            //

            for(int counter = 0; counter <= Settings.options.showerAmount; counter++)
            {
                RandomizeShowerPosition();

                GearItem newItem;

                if(Settings.options.itemSpawn < 4)
                {
                    newItem = showerItems[Settings.options.itemSpawn];
                    
                }
                else
                {
                    newItem = showerItems[UnityEngine.Random.Range(0,3)];
                }

                GearItem spawnedItem = GameManager.GetPlayerManagerComponent().InstantiateItemAtLocation(newItem, 1, showerItemSpawnpoint.transform.position, false);
                spawnedItem.transform.rotation = UnityEngine.Random.rotation;
                
                yield return new WaitForSeconds(Settings.options.showerSpeed * 0.007f);
            }
           
        }

        public static void LoadEmbeddedAssetBundle()
        {
            MemoryStream memoryStream;
            Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("TheFloppening.Resources.thefloppening");
            memoryStream = new MemoryStream((int)stream.Length);
            stream.CopyTo(memoryStream);

            assetBundle = AssetBundle.LoadFromMemory(memoryStream.ToArray());

            ragdollPrefabWolf = assetBundle.LoadAsset<GameObject>("WILDLIFE_Wolf_deoptimize");
            ragdollPrefabWolf.hideFlags = HideFlags.HideAndDontSave;
            GameObject.DontDestroyOnLoad(ragdollPrefabWolf);

            smallExplosionPrefab = assetBundle.LoadAsset<GameObject>("SmallExplosion");
            smallExplosionPrefab.hideFlags = HideFlags.HideAndDontSave;
            GameObject.DontDestroyOnLoad(smallExplosionPrefab);

            thumperPrefab = assetBundle.LoadAsset<GameObject>("Thumper");
            thumperPrefab.hideFlags = HideFlags.HideAndDontSave;
            GameObject.DontDestroyOnLoad(thumperPrefab);
        }
    }
}