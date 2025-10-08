using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ui_dialog_ScrollNode : UIBase
{
    public RectTransform content;
    public ui_dialog_ScrollBar childPrefab;


    Queue<ui_dialog_ScrollBar> childQue;
    List<ui_dialog_ScrollBar> activingPrefab;

    public override void initData()
    {
        childPrefab.gameObject.SetActive(false);
        childQue = new Queue<ui_dialog_ScrollBar>();
        activingPrefab = new List<ui_dialog_ScrollBar>();
    }
    
    public void showItems(List<PlotPanel.dialogMessData> willshowTag,Action<PlotPanel.dialogMessData> onclick)
    {
        if (activingPrefab.Count > 0)
            foreach (var i in activingPrefab)
            {
                i.gameObject.SetActive(false);
                childQue.Enqueue(i);
            }
        activingPrefab.Clear();
        ui_dialog_ScrollBar obj;
        foreach(var i in willshowTag)
        {
            if (childQue.Count <= 0)
            {
                obj = Instantiate(childPrefab);
                obj.initData();
                obj.transform.SetParent(content.transform, false);
            }
            else
                obj = childQue.Dequeue();
            obj.transform.SetAsFirstSibling();
            obj.setData(i, onclick);
            obj.gameObject.SetActive(true);
            activingPrefab.Add(obj);
        }
    }

    public void showTwoChoose(List<string> contextlist, Action<bool> chaction)
    {
        if (activingPrefab.Count > 0)
            foreach (var i in activingPrefab)
            {
                i.gameObject.SetActive(false);
                childQue.Enqueue(i);
            }
        activingPrefab.Clear();
    
        if (contextlist.Count != 2)
        {
            Debug.LogError("list need 2 count");return;
        }
        var a = getoneObj();
        a.transform.SetAsFirstSibling();
        a.setData2(contextlist[0], () => { chaction.Invoke(true); });
        a.gameObject.SetActive(true);
        activingPrefab.Add(a);
        a = getoneObj();
        a.transform.SetAsFirstSibling();
        a.setData2(contextlist[0], () => { chaction.Invoke(false); });
        a.gameObject.SetActive(true);
        activingPrefab.Add(a);

    }
    ui_dialog_ScrollBar getoneObj()
    {
        ui_dialog_ScrollBar obj;
        if (childQue.Count <= 0)
        {
            obj = Instantiate(childPrefab);
            obj.initData();
            obj.transform.SetParent(content.transform, false);
        }
        else
            obj = childQue.Dequeue();
        return obj;
    }
}
