//Script for loading 3D Models(GLTF) from Firebase into Unity at runtime using GLTF Model Loaderusing System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using Siccity.GLTFUtility;
using Firebase;
using Firebase.Extensions;
using Firebase.Storage;

public class FirebaseModelLoader : MonoBehaviour
{
    //string filePath = Application.persistentDataPath+"/model.glb";
    string filePath = $"{Application.persistentDataPath}/Files/model.glb";
    GameObject spaceShip;
    
   // string url = "https://firebasestorage.googleapis.com/v0/b/vrviewer-bee8f.appspot.com/o/sofa.glb?alt=media&token=acd2e49f-c45e-43f3-85bd-e92d16043af9";               //URL of the 3D model stored in Firebase Storage 
    string url="";
    FirebaseStorage storage;
    StorageReference storageReference;
    StorageReference spaceShipModel;

    // Start is called before the first frame update
    void Start()
    {
        
        //Application.persistDataPath stores the data at runtime to a specific location as per the platform
        //More details at:- https://docs.unity3d.com/ScriptReference/Application-persistentDataPath.html

        //filePath = $"{Application.persistentDataPath}/spaceShip.glb";

        spaceShip = new GameObject
        {
            name = "spaceShip"
        };

        //initialize storage reference
        storage = FirebaseStorage.DefaultInstance;
        storageReference = storage.GetReferenceFromUrl("gs://vrviewer-bee8f.appspot.com");

        spaceShipModel = storageReference.Child("sofa.glb");

    }

    // Update is called once per frame
    void Update()
    {

    }

    //Starts downloading the file from firebase
    public void startDownload(string url){
        DownloadFile(url, result =>{
            spaceShip = result;
        }
        );
    }
    // public void startDownload(string url,string p_name){
    //     DownloadFile(url,p_name, result =>{
    //         spaceShip = result;
    //     }
    //     );
    // }

    
    public void DownloadFile(string url, Action<GameObject> onResult)
    {
        //filePath = filePath+p_name+".glb";
        String path = filePath;      //GetFilePath(url); 
        GameObject obj = null;
        if (File.Exists(path))
        {
            Debug.Log("Found the same file locally, Loading!!!");
            
            LoadModel(path);
            File.Delete(path);
            return;
        }
        GameObject m = GameObject.Find("FirebaseManager");
        m.GetComponent<FirebaseModelLoader>().StartCoroutine(GetFileRequest(url, (UnityWebRequest req) =>
        {
            if (req.isNetworkError || req.isHttpError)
            {
                //Logging any errors that may happen
                Debug.Log("Found errors!!!"); 
                Debug.Log($"{req.error} : {req.downloadHandler.text}");
            }

            else
            {
                //Save the model fetched from firebase into spaceShip
                Debug.Log("Found Loading!!!"); 
                obj = LoadModel(path);
                obj.SetActive(false);
               onResult?.Invoke(obj);
                StopAllCoroutines();
                File.Delete(path);


            }
        }

        ));

    }

    string GetFilePath(string url)
    {
        string[] pieces = url.Split('/');
        string filename = pieces[pieces.Length - 1];

        return $"{filePath}{filename}";
    }

    public GameObject modelLoader(string h){
        return LoadModel(h);
    }
    GameObject LoadModel(string path)
    {
        //ResetSpaceShip();
        GameObject model = Importer.LoadFromFile(path);
        model.name = "furniture";

        model.transform.SetParent(spaceShip.transform);
        return model;
        /*ResetSpaceShip();

        GameObject model = Importer.LoadFromFile(filePath);

        model.transform.SetParent(spaceShip.transform);*/
    }

    IEnumerator GetFileRequest(string url, Action<UnityWebRequest> callback)
    {
        UnityWebRequest req = UnityWebRequest.Get(url);
        
            req.downloadHandler = new DownloadHandlerFile(filePath);
            while(req.isDone){
             yield return null;
            }

            yield return req.SendWebRequest();

            callback(req);

        
    }

    void ResetSpaceShip()
    {
        if (spaceShip != null)
        {
            foreach (Transform trans in spaceShip.transform)
            {
                Destroy(trans.gameObject);
            }
        }

    }

}