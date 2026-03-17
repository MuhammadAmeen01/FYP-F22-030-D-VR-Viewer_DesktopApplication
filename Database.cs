using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Database : MonoBehaviour
{
    
    private static Database instance;
    public productDatabase item;

    private void Awake(){

        if(instance == null){

            instance = this;
            DontDestroyOnLoad(gameObject);

        }
        else{

            Destroy(gameObject);

        }

    }

    //Retrieve items from Database by id
    public static Item GetProduct(string id)
    {
        return instance.item.Products.FirstOrDefault(i => i.product_id == id);
        // foreach (Item item in instance.item.Products)
        // {
        //     if(item.itemId == id)
        //         return item;
        // }
        // return null;

    }
    // public static Item GetProduct(string id)
    // {
    //     return instance.item.Products.FirstOrDefault(i => i.product_id == id);
    //     // foreach (Item item in instance.item.Products)
    //     // {
    //     //     if(item.itemId == id)
    //     //         return item;
    //     // }
    //     // return null;

    // }

        //Retrieve items from Database by Name
    public static List<Item> GetProductbyName(string name)
    {
        return instance.item.Products.FindAll(i => i.productName == name);
        // foreach (Item item in instance.item.Products)
        // {
        //     if(item.itemId == id)
        //         return item;
        // }
        // return null;

    }

        public static List<Item> GetAllProduct()
    {
        //return instance.item.Products(i => i.itemId == id);
         return instance.item.Products;
        // return null;

    }

}
