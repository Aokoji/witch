using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ui_header_getItem_ScrollNode : UIBase
{
    //负责获取物品显示，并渐隐消失
    public RectTransform content;
    public ui_header_getItem_ScrollBar childPrefab;

    Queue<ui_header_getItem_ScrollBar> childQue;
    List<ui_header_getItem_ScrollBar> activingChild;

    public override void initData()
    {
        childPrefab.gameObject.SetActive(false);
        childQue = new Queue<ui_header_getItem_ScrollBar>();
        activingChild = new List<ui_header_getItem_ScrollBar>();
    }

    public void showItem(string text,bool isget=true)
    {
        ui_header_getItem_ScrollBar obj;
        if (childQue.Count <= 0)
        {
            obj = Instantiate(childPrefab);
            obj.transform.SetParent(content.transform, false);
        }
        else
            obj = childQue.Dequeue();
        obj.transform.SetAsLastSibling();
        obj.setData(text, backScrollBar);
        activingChild.Add(obj);
    }

    void backScrollBar(ui_header_getItem_ScrollBar obj)
    {
        activingChild.Remove(obj);
        obj.gameObject.SetActive(false);
        childQue.Enqueue(obj);
    }

    public void setHeaderHideActiveNode()
    {
        //已经显示的拿掉
        if (activingChild.Count > 0)
            foreach(var i in activingChild)
            {
                i.gameObject.SetActive(false);
                childQue.Enqueue(i);
            }
        activingChild.Clear();
    }
}
