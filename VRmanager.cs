using System.Collections;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using Siccity.GLTFUtility;
//using UnityEngine.Resources;
using UnityEngine.XR.Management;
using UnityEngine.SceneManagement;
//using UnityEditor;
 
public class VRmanager : MonoBehaviour
{
    //This script mainly manages the viewinvr scene and its functions
    public GameObject plane;
    public GameObject[] env;
    //public GameObject ListEnv;
    //GameObject k = null;
    GameObject room=null;
    GameObject furniture = null;
    private void Update() {
        //k.transform.SetParent(plane.transform,true);
        if (Input.GetKeyDown(KeyCode.Escape))
        {
             XRGeneralSettings.Instance.Manager.DeinitializeLoader();
            File.Delete(Application.dataPath+"/Resources/model.glb");
            SceneManager.LoadScene("SampleScene");
            
            //Resources.UnloadAsset(Application.dataPath+"/Resources/room.glb");
        }
        //if(k==null){
        
            
            //k = Instantiate(Resources.Load("model.glb", typeof(GameObject))) as GameObject;
            //if(k==null){
            //Object asd = Resources.Load("model");
            //FirebaseModelLoader tmp = new FirebaseModelLoader();
            //k=Resources.Load<GameObject>("model");
            //furniture = Instantiate(k, Vector3.zero, Quaternion.identity);
            //GameObject k = Importer.LoadFromFile(Application.dataPath+"/Resources/model.glb");
            //k = tmp.modelLoader(Application.dataPath+"/Resources/model.glb");
            //furniture.transform.localScale += new Vector3(20,20,20);
            //Debug.Log("===================================================="+SceneManagerScript.instance.environs[0]+"=======================================");
            if(room==null){
            room = (Instantiate(env[SceneManagerScript.instance.sceneIndex]) as GameObject);
            }
            //tmp.startDownload(SceneManagerScript.instance.url);
            //furniture = GameObject.Find("furniture");

            room.SetActive(true);
            room.name = "room";
            room.transform.localPosition = new Vector3(0,0,0);
            //room.transform.localScale = new Vector3(30,30,30);
            //  furniture.transform.localPosition = new Vector3(0,10,0);
            //  furniture.transform.localScale = new Vector3(30,30,30);
            //  furniture.AddComponent<Rigidbody>();
            //  furniture.AddComponent<BoxCollider>();
            //GameObject room = (Instantiate(SceneManagerScript.instance.)
            //}
        //     if (OVRInput.Get(OVRInput.Button.One)){

        //         GameObject k = GameObject.Find("furniture");
        //         k.transform.localScale -= new Vector3(.1f,.1f,.1f);
        // }
        //   if (OVRInput.Get(OVRInput.Button.Two)){
        //     GameObject k = GameObject.Find("furniture");
        //     k.transform.localScale += new Vector3(0.1f,.1f,.1f);
        // }
        //}
    }
    public void Awake()
    {
        StartCoroutine(StartXRCoroutine());
    }
    public void Start(){
        //FirebaseModelLoader tmp = new FirebaseModelLoader();
        //tmp.startDownload(SceneManagerScript.instance.url);
            LoadAddress.loadMyAsset(SceneManagerScript.instance.url);
            
            //FirebaseModelLoader tmp = new FirebaseModelLoader();
            //GameObject k = tmp.modelLoader(Application.dataPath+"/Resources/room.glb");
            //k.transform.localScale += new Vector3(20,20,20);
    }
 
    // This function checks out startup arguments to see if we want VR
    // To do this, create a desktop shortcut and add the arg at the end.
    // Example: "C:\Path\To\Game.exe" --enable-vr
    private static bool GetArg(string name)
    {
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
        {
            Debug.Log($"Arg {i}: {args[i]}");
            if (args[i] == name)
            {
                return true;
            }
        }
        return false;
    }
    // From unity docs
    // https://docs.unity3d.com/Packages/com.unity.xr.management@4.0/manual/EndUser.html
    public IEnumerator StartXRCoroutine()
    {
        //var enableVRArg = "--enable-vr";
 
        // Only run the code block when we want VR
        Debug.Log("Looking if VR should enable");
        if (true)
        {
            Debug.Log("Initializing XR...");
            yield return XRGeneralSettings.Instance.Manager.InitializeLoader();
 
            if (XRGeneralSettings.Instance.Manager.activeLoader == null)
            {
                Debug.LogError("Initializing XR Failed. Check Editor or Player log for details.");
            }
            else
            {
                Debug.Log("Starting XR...");
                XRGeneralSettings.Instance.Manager.StartSubsystems();
            }
        }
        // else
        // {
        //     Debug.Log("Did not find VR arg, starting in 2D");
        // }
    }

     
}