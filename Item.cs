using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Assets/Items")]

public class Item : ScriptableObject
{
    public string product_id;
    public string productName;
    [TextArea]
    public string product_desc;
    public string product_link;
    public Sprite product_img;
    public string product_cat;

}
