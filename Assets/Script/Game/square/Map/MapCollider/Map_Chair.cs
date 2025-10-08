using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Map_Chair : Map_Connect
{
    public override void setConnect()
    {
        base.setConnect();
        //坐下 弹窗要吃点什么
        PanelManager.Instance.OpenPanel(E_UIPrefab.CookPanel);
    }
}
