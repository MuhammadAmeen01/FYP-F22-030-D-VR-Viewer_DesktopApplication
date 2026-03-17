using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GridCatalog : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,IPointerDownHandler
{
    // Start is called before the first frame update
    public GameObject itemList;
    public GameObject backButton;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //LeanTween animation
    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        //Output to console the GameObject's name and the following message
        
        LeanTween.scale(gameObject, new Vector3(1.1f, 1.1f, 1.1f),0.5f);
    }
    //Detect when Cursor leaves the GameObject
    public void OnPointerExit(PointerEventData pointerEventData)
    {
        //Output the following message with the GameObject's name
        Debug.Log("Cursor Exiting " + name + " GameObject");
        LeanTween.scale(gameObject, new Vector3(1f, 1f, 1f), 0.5f);
    }

    public void OnPointerDown(PointerEventData pointerEventData)
    {
        //backButton.SetActive(true);
        // GameObject m = GameObject.Find("PanelParent");
        // GameObject l = (Instantiate (backButton) as GameObject);
        // l.transform.SetParent(m.transform,false);
        //Output the following message with the GameObject's name
        Debug.Log("Mouse clicked on " + name + " GameObject");
        //GameObject.Find("")
        UIcontroller.viewProductDesc(name,itemList);
        //LeanTween.scale(gameObject, new Vector3(1f, 1f, 1f), 0.5f);
    }
}

