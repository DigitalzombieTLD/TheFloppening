using MelonLoader;
using UnityEngine;
using Il2CppInterop;
using Il2CppInterop.Runtime.Injection; 
using System.Collections;
using Il2Cpp;
using Harmony;
using System.Diagnostics.Metrics;

namespace TheFloppening
{
    public class Ragdoll : MonoBehaviour
    {
        public Ragdoll(IntPtr intPtr) : base(intPtr)
        {
        }

        public bool _isSetup = false;
        public RagdollType _ragdollType;
        
        public BaseAi _vanillaRigdAi;
        public GameObject _vanillaRigParent;
        public GameObject _vanillaRig;
        public GameObject _vanillaGameData;
        public GameObject _vanillaOrigin;
        public Animator _vanillaRigAnimator;
        public GameObject _vanillaMeshParent;
        public SkinnedMeshRenderer _vanillaMeshRenderer;
        public SkinnedMeshRenderer _vanillaMeshRendererEyes;

        public List<GameObject> _vanillaBones = new List<GameObject>();
        public List<Quaternion> _vanillaBonesStartRotations = new List<Quaternion>();
        
        public GameObject _ragdollParent;
        public GameObject _ragdollRig;
        public GameObject _ragdollGameData;
        public GameObject _ragdollOrigin;
        public GameObject _ragdollMeshParent;
        public SkinnedMeshRenderer _ragdollMeshRenderer;
        public SkinnedMeshRenderer _ragdollMeshRendererEyes;

        public List<GameObject> _ragdollBones = new List<GameObject>();
        public List<ConfigurableJoint> _ragdollJoints = new List<ConfigurableJoint>();
        public List<Rigidbody> _ragdollRBs = new List<Rigidbody>();

        List<Quaternion> cacheRotation = new List<Quaternion>();

        public string[] boneNamesWolf = 
        {
                    //"WOLF:wolf_COG",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_tail1",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_tail1/WOLF:wolf_tail2",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_tail1/WOLF:wolf_tail2/WOLF:wolf_tail3",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_tail1/WOLF:wolf_tail2/WOLF:wolf_tail3/WOLF:wolf_tail4",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_tail1/WOLF:wolf_tail2/WOLF:wolf_tail3/WOLF:wolf_tail4/WOLF:wolf_tail5",
                    //"WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_tail1/WOLF:wolf_tail2/WOLF:wolf_tail3/WOLF:wolf_tail4/WOLF:wolf_tail5/WOLF:wolf_tail_end",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_left_thigh",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_left_thigh/WOLF:wolf_left_calf",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_left_thigh/WOLF:wolf_left_calf/WOLF:wolf_left_horseLink",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_left_thigh/WOLF:wolf_left_calf/WOLF:wolf_left_horseLink/WOLF:wolf_left_foot",
                    //"WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_left_thigh/WOLF:wolf_left_calf/WOLF:wolf_left_horseLink/WOLF:wolf_left_foot/WOLF:wolf_left_toes",
                    //"WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_left_thigh/WOLF:wolf_left_calf/WOLF:wolf_left_horseLink/WOLF:wolf_left_foot/WOLF:wolf_left_toes/WOLF:wolf_left_toes_end",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_right_thigh",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_right_thigh/WOLF:wolf_right_calf",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_right_thigh/WOLF:wolf_right_calf/WOLF:wolf_right_horseLink",
                    "WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_right_thigh/WOLF:wolf_right_calf/WOLF:wolf_right_horseLink/WOLF:wolf_right_foot",
                    //"WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_right_thigh/WOLF:wolf_right_calf/WOLF:wolf_right_horseLink/WOLF:wolf_right_foot/WOLF:wolf_right_toes",
                    //"WOLF:wolf_COG/WOLF:wolf_pelvis/WOLF:wolf_right_thigh/WOLF:wolf_right_calf/WOLF:wolf_right_horseLink/WOLF:wolf_right_foot/WOLF:wolf_right_toes/WOLF:wolf_right_toes_end",
                    "WOLF:wolf_COG/WOLF:wolf_spine1",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_neck1",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_neck1/WOLF:wolf_neck2",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_neck1/WOLF:wolf_neck2/WOLF:wolf_neck3",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_neck1/WOLF:wolf_neck2/WOLF:wolf_neck3/WOLF:wolf_head",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_left_shoulder",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_left_shoulder/WOLF:wolf_left_arm",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_left_shoulder/WOLF:wolf_left_arm/WOLF:wolf_left_forearm",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_left_shoulder/WOLF:wolf_left_arm/WOLF:wolf_left_forearm/WOLF:wolf_left_wrist",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_left_shoulder/WOLF:wolf_left_arm/WOLF:wolf_left_forearm/WOLF:wolf_left_wrist/WOLF:wolf_left_hand",
                    //"WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_left_shoulder/WOLF:wolf_left_arm/WOLF:wolf_left_forearm/WOLF:wolf_left_wrist/WOLF:wolf_left_hand/WOLF:wolf_left_fingers",
                    //"WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_left_shoulder/WOLF:wolf_left_arm/WOLF:wolf_left_forearm/WOLF:wolf_left_wrist/WOLF:wolf_left_hand/WOLF:wolf_left_fingers/WOLF:wolf_left_fingers_end",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_right_shoulder",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_right_shoulder/WOLF:wolf_right_arm",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_right_shoulder/WOLF:wolf_right_arm/WOLF:wolf_right_forearm",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_right_shoulder/WOLF:wolf_right_arm/WOLF:wolf_right_forearm/WOLF:wolf_right_wrist",
                    "WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_right_shoulder/WOLF:wolf_right_arm/WOLF:wolf_right_forearm/WOLF:wolf_right_wrist/WOLF:wolf_right_hand",
                    //"WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_right_shoulder/WOLF:wolf_right_arm/WOLF:wolf_right_forearm/WOLF:wolf_right_wrist/WOLF:wolf_right_hand/WOLF:wolf_right_fingers",
                    //"WOLF:wolf_COG/WOLF:wolf_spine1/WOLF:wolf_spine2/WOLF:wolf_right_shoulder/WOLF:wolf_right_arm/WOLF:wolf_right_forearm/WOLF:wolf_right_wrist/WOLF:wolf_right_hand/WOLF:wolf_right_fingers/WOLF:wolf_right_fingers_end"
        };



        public void GetVanillaObjects()
        {
            if (_ragdollType == RagdollType.Wolf)
            {
                _vanillaRig = _vanillaRigParent.transform.FindChild("Wolf_Rig").gameObject;
                _vanillaGameData = _vanillaRig.transform.FindChild("WOLF:GAME_DATA").gameObject;
                _vanillaOrigin = _vanillaGameData.transform.FindChild("WOLF:origin").gameObject;
                _vanillaMeshParent = _vanillaRig.transform.FindChild("WOLF:wolf_mesh").gameObject;
                _vanillaMeshRenderer = _vanillaMeshParent.transform.FindChild("WOLF:mesh_body").gameObject.GetComponent<SkinnedMeshRenderer>();
                _vanillaMeshRendererEyes = _vanillaMeshParent.transform.FindChild("WOLF:mesh_eyes").gameObject.GetComponent<SkinnedMeshRenderer>();

                foreach (string singleString in boneNamesWolf)
                {               
                    _vanillaBones.Add(_vanillaOrigin.transform.FindChild(singleString).gameObject);
    
                    _vanillaBonesStartRotations.Add(_vanillaBones[_vanillaBones.Count - 1].transform.rotation);
                }
            }
        }

        public void GetRagdollObjects()
        {
            if (_ragdollType == RagdollType.Wolf)
            {
                if(!TheFloppeningMain.ragdollPrefabWolf)
                {
                    MelonLogger.Msg("prefab null");
                }

                _ragdollParent = GameObject.Instantiate(TheFloppeningMain.ragdollPrefabWolf);
                _ragdollRig = _ragdollParent.transform.FindChild("Wolf_Rig").gameObject;
                _ragdollGameData = _ragdollRig.transform.FindChild("WOLF:GAME_DATA").gameObject;
                _ragdollOrigin = _ragdollGameData.transform.FindChild("WOLF:origin").gameObject;
                _ragdollMeshParent = _ragdollRig.transform.FindChild("WOLF:wolf_mesh").gameObject;
                _ragdollMeshRenderer = _ragdollMeshParent.transform.FindChild("WOLF:mesh_body").gameObject.GetComponent<SkinnedMeshRenderer>();
                _ragdollMeshRendererEyes = _ragdollMeshParent.transform.FindChild("WOLF:mesh_eyes").gameObject.GetComponent<SkinnedMeshRenderer>();

                foreach (string singleString in boneNamesWolf)
                {
                    _ragdollBones.Add(_ragdollOrigin.transform.FindChild(singleString).gameObject);
                    _ragdollJoints.Add(_ragdollBones[_ragdollBones.Count - 1].GetComponent<ConfigurableJoint>());
                    cacheRotation.Add(_ragdollJoints[_ragdollJoints.Count - 1].transform.localRotation);

                    ConfigurableJointExtensions.SetupAsCharacterJoint(_ragdollJoints[_ragdollJoints.Count - 1]);

                    _ragdollRBs.Add(_ragdollBones[_ragdollBones.Count - 1].GetComponent<Rigidbody>());

                    _ragdollRBs[_ragdollRBs.Count - 1].solverIterations = 9;
                    _ragdollRBs[_ragdollRBs.Count - 1].solverVelocityIterations = 9;
                    _ragdollRBs[_ragdollRBs.Count - 1].maxAngularVelocity = 22;
                }
            }
        }


        public void SetupRagdoll(BaseAi ai, RagdollType ragdollType)
        {
            _ragdollType = ragdollType;
            _vanillaRigdAi = ai;

            _vanillaRigParent = _vanillaRigdAi.gameObject;
            _vanillaRigAnimator = _vanillaRigParent.GetComponent<Animator>();
            _vanillaRigAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            

            AnimatorUtility.DeoptimizeTransformHierarchy(_vanillaRigParent);

            GetVanillaObjects();
            GetRagdollObjects();

            MoveObjectsAround();

            //_vanillaRigAnimator.enabled = false;
            _vanillaMeshRenderer.enabled = false;

            _isSetup = true;
        }

        public void MoveObjectsAround()
        {
            // Move rig
            _ragdollRig.transform.parent = _vanillaRigParent.transform;
            _ragdollRig.name = "Wolf_Rig_Ragdoll";
            _ragdollRig.transform.position = _vanillaRig.transform.localPosition;
            _ragdollRig.transform.rotation = _vanillaRig.transform.localRotation;

            _ragdollMeshParent.transform.parent = _vanillaRig.transform;
            _ragdollMeshParent.name = "WOLF:wolf_mesh_ragdoll";
            _ragdollMeshParent.transform.localPosition = _vanillaMeshParent.transform.localPosition;
            _ragdollMeshParent.transform.localRotation = _vanillaMeshParent.transform.localRotation;            
        }

        public void Update()
        {
            if(_isSetup)
            {
                int counter = 0;
               

                // Apply rotation .... maybe
                foreach(GameObject singleVanillaBone in _vanillaBones)
                {
                    ConfigurableJointExtensions.SetTargetRotationLocal(_ragdollJoints[counter], _vanillaBones[counter].transform.localRotation, cacheRotation[counter]);
                    counter++;
                }
                _vanillaMeshRenderer.enabled = false;
                _vanillaRigAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            }
        }
    }
}