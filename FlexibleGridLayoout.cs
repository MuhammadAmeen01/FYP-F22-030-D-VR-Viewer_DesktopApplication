using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FlexibleGridLayoout : LayoutGroup
{


    public int rows;
    public int columns=4;
    public Vector2 cellSize;
    public Vector2 spacing;

    //Makes the UI adapt according to changing numbers of products in database
    public override void CalculateLayoutInputHorizontal ()
    {
        base.CalculateLayoutInputHorizontal();
        float sqrtRt = Mathf.Sqrt(transform.childCount);
        rows = Mathf.CeilToInt(sqrtRt);
        //columns = Mathf.CeilToInt(sqrtRt);

        float parentWidth = rectTransform.rect.width;
        float parentHeigt = rectTransform.rect.height;


        float cellWidth = (parentWidth / (float)columns) - ((spacing.x / (float)columns)* 2)-(padding.left / (float)columns) - (padding.right / (float)columns);
        float cellHeight = 107.2235f;//(parentHeigt/(float)rows)-((spacing.y / (float)rows)*2)-(padding.top / (float)rows)-(padding.bottom / (float)rows);

        //float cellWidth = parentWidth / (float)columns;
        //float cellHeight = parentHeigt / (float)rows;

        cellSize.x = cellWidth;
        cellSize.y = cellHeight;

        int columnCount = 0;
        int rowCount = 0;
        int temp = 0;
        //gridChildCount();


        for (int i = 0; i < rectChildren.Count; i++)
        {

            
            rowCount = i / columns;
            

            

            //temp = i / columns;
            columnCount = i % columns;
            
            var item = rectChildren[i];

            var xPos = (cellSize.x * columnCount)+(spacing.x*columnCount)+padding.left;

            var yPos = (cellSize.y * rowCount)+ (spacing.y * rowCount) + padding.top;

            SetChildAlongAxis(item, 0, xPos, cellSize.x);

            SetChildAlongAxis(item, 1, yPos, cellSize.y);
        }
        

    }


    public void gridChildCount()
    {
        //if (temp > rowCount && rowCount > 2)

        int x = transform.childCount / columns;
        //gameObject.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, parentHeigt + 100);
        if (x > 2)
        {
            RectTransform ChangeRectTransform = gameObject.GetComponent<RectTransform>();
            ChangeRectTransform.offsetMin = new Vector2(ChangeRectTransform.offsetMin.x, ChangeRectTransform.offsetMin.y - (x)*(110));
            //temp = rowCount;
        }
            // gameObject.RectTransform.sizeDelta = new Vector2(parentWidth, parentHeigt+100);
        
    }

    public override void CalculateLayoutInputVertical()
    {
        
    }


    public override void SetLayoutHorizontal()
    {
        
    }

    public override void SetLayoutVertical()
    {
        
    }



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
