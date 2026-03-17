using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class SceneManagerScript : MonoBehaviour
{
    //This Script manages the scenes
    public GameObject LoadingSceneManager;
    public static SceneManagerScript instance;

    public GameObject[] environs;
    public string p_name;
    public GameObject target;

    private int SceneIndex;

    public int sceneIndex{
        get{return SceneIndex;}
        set{SceneIndex=value;}
    }

    private string URL;
    public string url{
        get{return URL;}
        set{URL=value;}
    }
    // Start is called before the first frame update
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            //Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnLevelFinishedLoading;
    }


    private void OnDisabled()
    {
        SceneManager.sceneLoaded -= OnLevelFinishedLoading;
    }

    void OnLevelFinishedLoading(Scene scene,LoadSceneMode mode)
    {

        // if(scene.name=="LoadingScreen")
        // {
        //     LoadingScreen load=new LoadingScreen();
        //     load.LoadNextScene("ViewInVR");
        // }
        if(scene.name=="LoadingScreen")
        {
            
            GameObject loading=(Instantiate(LoadingSceneManager) as GameObject);
            
        }
        if (scene.name == "ViewInVR")
        {
            GameObject s =Instantiate(target);
            //FirebaseModelLoader tmp = new FirebaseModelLoader();
            //GameObject k = tmp.modelLoader(Application.dataPath+"/Resources/model.glb");
            //GameObject k;
            //k=Resources.Load<GameObject>("model");
            //k.transform.localScale += new Vector3(20,20,20);
            //Debug.Log("===================================================="+environs[0]+"=======================================");
        }

    }
}
