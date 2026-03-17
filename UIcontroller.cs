using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System;

public class UIcontroller : MonoBehaviour
{
    public GameObject pop;
    public static GameObject objectPanel;
    public GameObject parentGameObject;
    public GameObject gridPanel;
    public List<Item> Products;
     public GameObject PanelMenu;
     public GameObject CartMenu;
     public GameObject prefabName;
     public Item productGameobject;
     public GameObject searchBar;
     public GameObject backButton;
     public GameObject prefabFirebase;
     public GameObject prefabLoadingScreen;
     public GameObject Heading;
     public static String link;
     
     public GameObject LoadingScreenprefab;
     public GameObject target;
     //public GameObject popUpManager;
     [SerializeField] int timeToWait = 5;
RectTransform rt;
    public void viewObjectDetails(){



    }

   void Start()
   {

        rt = gridPanel.GetComponent<RectTransform>();
        showAll();
//LoadingScreenprefab = (Instantiate(prefabLoadingScreen as GameObject));
        //GameObject Fbase = (Instantiate(prefabFirebase as GameObject));
        //Fbase.name = Fbase.name.Replace("(Clone)","");

   }
    
    //Manages SideNavBar
    public void ShowHideMenu()
    {
        
        LeanTween.moveX(PanelMenu, PanelMenu.transform.position.x + 68.0f, 0.4f);
        RectTransformScript.SetLeft(rt,212.92f);
        RectTransformScript.SetTop(rt,47.848f);
        //float x = Math
        decimal d = Decimal.Parse("3.814697E-06", System.Globalization.NumberStyles.Float);
        RectTransformScript.SetBottom(rt,(float)d);
        RectTransformScript.SetRight(rt,0);
      
        //LeanTween.moveX(PanelMenu, PanelMenu.transform.position.x + 68.0f, 0.5f);
        //Button btn=yourButton.GetComponent<Button>();
        //btn.SetActive(false);
    }

        
    //Manages cart
    public void ShowcartMenu()
    {
        
        LeanTween.moveX(CartMenu, CartMenu.transform.position.x - 68.0f, 0.4f);
        RectTransformScript.SetLeft(rt,212.92f);
        RectTransformScript.SetTop(rt,47.848f);
        //float x = Math
        decimal d = Decimal.Parse("3.814697E-06", System.Globalization.NumberStyles.Float);
        RectTransformScript.SetBottom(rt,(float)d);
        RectTransformScript.SetRight(rt,0);
      
        //LeanTween.moveX(PanelMenu, PanelMenu.transform.position.x + 68.0f, 0.5f);
        //Button btn=yourButton.GetComponent<Button>();
        //btn.SetActive(false);
    }

    public void HideCartMenu()
    {

        LeanTween.moveX(CartMenu, CartMenu.transform.position.x+68.0f, 0.5f);
        RectTransformScript.SetLeft(rt,0.0001220702f);
        RectTransformScript.SetTop(rt,47.848f);
        //float x = Math
        decimal d = Decimal.Parse("3.814697E-06", System.Globalization.NumberStyles.Float);
        RectTransformScript.SetBottom(rt,(float)d);
        decimal f = Decimal.Parse("-6.103524E-05", System.Globalization.NumberStyles.Float);
        RectTransformScript.SetRight(rt,(float)f);
        //Button btn=yourButton.GetComponent<Button>();
        //btn.SetActive(true);
    }

        public void HideMenu()
    {

        LeanTween.moveX(PanelMenu, PanelMenu.transform.position.x-68.0f, 0.5f);
        RectTransformScript.SetLeft(rt,0.0001220702f);
        RectTransformScript.SetTop(rt,47.848f);
        //float x = Math
        decimal d = Decimal.Parse("3.814697E-06", System.Globalization.NumberStyles.Float);
        RectTransformScript.SetBottom(rt,(float)d);
        decimal f = Decimal.Parse("-6.103524E-05", System.Globalization.NumberStyles.Float);
        RectTransformScript.SetRight(rt,(float)f);
        //Button btn=yourButton.GetComponent<Button>();
        //btn.SetActive(true);
    }
    //---------------------------------------------------------------
    /*public static void SetLeft(this RectTransform rt, float left)
     {
        gridPanel.GetComponent<RectTransform>().offsetMin = new Vector2(left, gridPanel.GetComponent<RectTransform>().offsetMin.y);
         //rt.offsetMin = new Vector2(left, rt.offsetMin.y);
     }
 
     public static void SetRight(this RectTransform rt, float right)
     {
        gridPanel.GetComponent<RectTransform>().offsetMax = new Vector2(-right, gridPanel.GetComponent<RectTransform>().offsetMax.y);
         //rt.offsetMax = new Vector2(-right, rt.offsetMax.y);
     }
 
     public static void SetTop(this RectTransform rt, float top)
     {
        gridPanel.GetComponent<RectTransform>().offsetMax = new Vector2(gridPanel.GetComponent<RectTransform>().offsetMax.x,-top);
         //rt.offsetMax = new Vector2(rt.offsetMax.x, -top);
     }
 
     public static void SetBottom(this RectTransform rt, float bottom)
     {
        gridPanel.GetComponent<RectTransform>().offsetMin = new Vector2(gridPanel.GetComponent<RectTransform>().offsetMin.x,bottom);
         //rt.offsetMin = new Vector2(rt.offsetMin.x, bottom);
     }*/
     //---------------------------------------------------------------
    
    //Function to communicate with scriptable objects
    public void getItems(){

        Products=Database.GetAllProduct();

    }

    //Displays all products in catalog
    public void showAll(){
        Products=Database.GetAllProduct();

        foreach (Transform child in parentGameObject.transform) {
             GameObject.Destroy(child.gameObject);
         }

        foreach (Item item in Products)
         {
            Debug.Log(item.productName);
            GameObject h = (Instantiate (prefabName) as GameObject);
            Vector3 t = new Vector3(h.transform.position.z,h.transform.position.y,273f);
            h.transform.SetParent(parentGameObject.transform,false);
            h.name=item.product_id;
//           h.transform.parent = parentGameObject.transform;
           TextMeshProUGUI txt = h.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
           Debug.Log(h.transform.GetChild(0));
           txt.text = item.productName;

           h.transform.parent = parentGameObject.transform;
           h.transform.GetChild(1).GetComponent<Image>().sprite=item.product_img;
            //h.transform.position-=t;
            //h.transform.position += t;  
           //h.transform.position = new Vector3(h.transform.position.x, h.transform.position.y, 0f);      
         }
        

    }

    //Displays product detail menu using Scriptable objects
    public void selectProduct(){
        Console.Write("hahahahahah");
        Products=Database.GetAllProduct();
        Item tempitem=Database.GetProduct(gameObject.name);
        if(tempitem!=null)
        {
            Debug.Log(tempitem.productName);
            GameObject h = (Instantiate (prefabName) as GameObject);
            Vector3 t = new Vector3(h.transform.position.z,h.transform.position.y,273f);
            h.transform.SetParent(parentGameObject.transform,false);
//          h.transform.parent = parentGameObject.transform;
            TextMeshProUGUI txt = h.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            Debug.Log(h.transform.GetChild(0));
            txt.text = tempitem.productName;

            h.transform.parent = parentGameObject.transform;
            h.transform.GetChild(1).GetComponent<Image>().sprite=tempitem.product_img;
            //h.transform.position-=t;
            //h.transform.position += t;  
            //h.transform.position = new Vector3(h.transform.position.x, h.transform.position.y, 0f);    
        }  

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log(this.gameObject.name + "jajshdahdijakldalsdjalskj Was Clicked.");
    }

    public static void viewProductDesc(String ID,GameObject m){

        GameObject s = GameObject.Find("Catalog1");
        //GameObject s1 = GameObject.Find("");
        GameObject l = (Instantiate (m) as GameObject);
        l.transform.SetParent(s.transform.parent,false);
        m.SetActive(true);
        s.SetActive(false);
        //backButton.SetActive(true);
        //Products=Database.GetAllProduct();
        Item tempitem=Database.GetProduct(ID);
        if(tempitem!=null)
        {
            Debug.Log(tempitem.productName);
            //GameObject h = (Instantiate (m) as GameObject);
            //Vector3 t = new Vector3(h.transform.position.z,h.transform.position.y,273f);
            //h.transform.SetParent(parentGameObject.transform,false);
//          h.transform.parent = parentGameObject.transform;
            TextMeshProUGUI txt = l.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            Debug.Log(l.transform.GetChild(0));
            txt.text = tempitem.productName;
            //l.transform.parent = parentGameObject.transform;
            l.transform.GetChild(1).GetComponent<Image>().sprite=tempitem.product_img;
            TextMeshProUGUI txtDesc = l.transform.GetChild(3).GetComponent<TextMeshProUGUI>();
            txtDesc.text = tempitem.product_desc;
            //h.transform.position-=t;
            //h.transform.position += t;  
            //h.transform.position = new Vector3(h.transform.position.x, h.transform.position.y, 0f);
            
            link = tempitem.productName;
            
        }  
        Debug.Log(s.name);

    }

    //Returns searched products
    public void SearchProduct(){

        String name =searchBar.GetComponent<TMP_InputField>().text;

        Products=Database.GetProductbyName(name);

        foreach (Transform child in parentGameObject.transform) {
             GameObject.Destroy(child.gameObject);
         }

        foreach (Item item in Products)
         {
            Debug.Log(item.productName);
            GameObject h = (Instantiate (prefabName) as GameObject);
            Vector3 t = new Vector3(h.transform.position.z,h.transform.position.y,273f);
            h.transform.SetParent(parentGameObject.transform,false);
            h.name=item.product_id;
//           h.transform.parent = parentGameObject.transform;
           TextMeshProUGUI txt = h.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
           Debug.Log(h.transform.GetChild(0));
           txt.text = item.productName;

           h.transform.parent = parentGameObject.transform;
           h.transform.GetChild(1).GetComponent<Image>().sprite=item.product_img;
            //h.transform.position-=t;
            //h.transform.position += t;  
           //h.transform.position = new Vector3(h.transform.position.x, h.transform.position.y, 0f);      
         }


    }
    public void DestroyObject(){

        GameObject s = GameObject.Find("ObjectDetails 1(Clone)");
        if(s!=null){
            GameObject.DestroyObject(s);
            parentGameObject.SetActive(true);
        }

    }
    

    public void ShowPopUp(){
        GameObject PopUp = (Instantiate(pop) as GameObject);
        GameObject tt = GameObject.Find("Canvas");
        PopUp.transform.SetParent(tt.transform,false);
        PopUp.transform.SetAsLastSibling();
    }
    public void viewObject()
    {
        int s = int.Parse(UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name);
        SceneManagerScript.instance.sceneIndex = s;
        Debug.Log(s+"Selected scene");
        //GameObject pop = (Instantiate (popUpManager) as GameObject);
        //FirebaseModelLoader tmp = new FirebaseModelLoader();
        Debug.Log(link);
        SceneManager.LoadScene("ViewInVR");
        SceneManagerScript.instance.url = link;
        //tmp.startDownload(link);
        
        //StartCoroutine(WaitForTime());
    }

    /*public void popUpMenu()
    {
        Instantiate()
    }*/

//  IEnumerator WaitForTime()
// {
// yield return new WaitForSeconds(timeToWait); 
// LoadNextScene();
// }
// void LoadNextScene()
// {
// SceneManager.LoadScene("ViewInVR");
// GameObject s =Instantiate(target);
// FirebaseModelLoader tmp = new FirebaseModelLoader();
// GameObject k = tmp.modelLoader(Application.dataPath+"/Resources/model.glb");
// k.transform.localScale += new Vector3(20,20,20);

// }

}
