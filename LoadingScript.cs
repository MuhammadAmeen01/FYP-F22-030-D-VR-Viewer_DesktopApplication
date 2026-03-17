using System.Collections;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScript : MonoBehaviour
{
    // Start is called before the first frame update

public GameObject target;
[SerializeField] int timeToWait = 0;
int currentSceneIndex;
    // Update is called once per frame
    void Update()
    {
        
    }


// Start is called before the first frame update O references

void Start(){
currentSceneIndex = SceneManager.GetActiveScene().buildIndex; 
if (currentSceneIndex == 0)
{

}
//StartCoroutine(WaitForTime());



//IEnumerator WaitForTime()
//{
//yield return new WaitForSeconds(timeToWait);


LoadNextScene();
}
void LoadNextScene()
{
SceneManager.LoadScene("ViewInVR");
//GameObject s =Instantiate(target);
//FirebaseModelLoader tmp = new FirebaseModelLoader();
//GameObject k = tmp.modelLoader(Application.dataPath+"/Resources/model.glb");
//k.transform.localScale += new Vector3(20,20,20);

}




}



