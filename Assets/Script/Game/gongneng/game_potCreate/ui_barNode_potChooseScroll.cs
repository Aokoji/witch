using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//炼金 选择配方组件
public class ui_barNode_potChooseScroll : UIBase
{
    public GameObject imgnormal;
    public GameObject imgchoose;
    public ui_itemNodeSmall icon;
    public Text sname;
    public Button nodebtn;

    Action<ui_barNode_potChooseScroll> chooseAction;
    t_Potion _data;

    public t_Potion getData() { return _data; }

    public int getID() { return _data.id; }
    public void initData(int id,Action<ui_barNode_potChooseScroll> chooseaction)
    {
        _data = Config_t_Potion.getOne(id);
        chooseAction = chooseaction;
        sname.text = _data.sname;
        icon.initData(id);
        nodebtn.onClick.AddListener(onClick);
        imgnormal.SetActive(true);
        imgchoose.SetActive(false);
    }

    void onClick()
    {
        chooseAction?.Invoke(this);
        imgnormal.SetActive(false);
        imgchoose.SetActive(true);
    }

    public void setUnchoose()
    {
        imgnormal.SetActive(true);
        imgchoose.SetActive(false);
    }
}
