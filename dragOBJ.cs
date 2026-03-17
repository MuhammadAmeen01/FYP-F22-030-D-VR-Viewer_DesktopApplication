using UnityEngine;

public class dragOBJ : MonoBehaviour
{
 public Transform pointer;
[Header("Select to include in Drag")]
 public bool x;
 public bool y;
 public bool z;
 [SerializeField]
 private float rotateSpeed = 100f;
 public void Drag(){
   
    GameObject k = GameObject.Find("furniture");
    k.GetComponent<Rigidbody>().velocity=new Vector3(0f,0f,0f);
    float newX =  x?pointer.position.x:k.transform.position.x;
    float newy =  y?pointer.position.y:k.transform.position.y;
    float newZ =  z?pointer.position.z:k.transform.position.z;
    k.transform.position = new Vector3(newX,newy,newZ);
        //transform.position = new Vector3(newX,newy+5,newZ);
    if (OVRInput.Get(OVRInput.Button.One)){

                k = GameObject.Find("furniture");
                k.gameObject.transform.Rotate(new Vector3(0, 1, 0));
                //k.transform.Rotate(Vector3.right*rotateSpeed*Time.deltaTime);
        }
          if (OVRInput.Get(OVRInput.Button.Two)){
           k = GameObject.Find("furniture");
            k.gameObject.transform.Rotate(new Vector3(0, -1, 0));
        } 

 }



}
