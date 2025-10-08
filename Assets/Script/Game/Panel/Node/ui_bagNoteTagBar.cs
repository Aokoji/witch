using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ui_bagNoteTagBar : UIBase
{
    public GameObject imgbase;
    public Transform pos1;
    public Transform pos2;
    public Button clickbtn;
    public bagNoteType bartype;

    Action<ui_bagNoteTagBar> callback;
    public void initData(Action<ui_bagNoteTagBar> onclick)
    {
        clickbtn.onClick.AddListener(clickaction);
        callback = onclick;
        resetData();
    }
    public void resetData()
    {
        imgbase.transform.position = pos1.transform.position;
    }
    public void setChoose()
    {
        imgbase.transform.position = pos2.transform.position;
    }

    void clickaction()
    {
        callback?.Invoke(this);
    }
}
