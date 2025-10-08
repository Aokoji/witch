using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

public class TipsBase: UIBase
{
    public Text context;
    public Action callback;
    public Action callback2;
    public bool allowClick;

    public virtual void sinit() { }
    public virtual void init(string str, Action act = null, Action act2 = null)
    {
        context.text = str;
        callback = act;
        callback2 = act2;
        allowClick = false;
    }
    public virtual void setString2(string str) { }
    public virtual void init(object whatthing) { }
    public virtual void play() { }

    public virtual void playTip4(List<int> items, string str, Action callback) { }

    public virtual void messTip(Vector3 pos,t_Item data) { }
    public virtual void messTipEquip(Vector3 pos,EquipData eqp) { }
    public virtual void messTip2(string context,Vector3 pos) { }
}

public enum E_TipPrefab
{
    Tips1,
    Tips2,
    Tips3,
    Tips4,
    MessTip,
    MessTip2,
    uicommon,
}