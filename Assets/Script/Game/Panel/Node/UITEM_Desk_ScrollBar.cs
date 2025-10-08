using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITEM_Desk_ScrollBar : UIBase
{
    public Text context;
    public GameObject lightObj;

    public Action<UITEM_Desk_ScrollBar> onclick;

    Button selfbtn;
    t_Magic _data;
    public int getID() { return _data.id; }

    //设置图纸id,进度
    public void setData(int id,int jindu)
    {
        _data = Config_t_Magic.getOne(id);
        lightObj.SetActive(false);
        context.text = _data.sname;
        if (selfbtn == null)
            selfbtn = GetComponent<Button>();
        else
            selfbtn.onClick.RemoveAllListeners();
        selfbtn.onClick.AddListener(() => { onclick(this); });
    }


    //设置高亮
    public void setLight()
    {
        lightObj.SetActive(true);
    }
    public void setNromal()
    {
        lightObj.SetActive(false);
    }
}
