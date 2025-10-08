using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Map_QuestSign : Map_Connect
{
    public override void setConnect()
    {
        base.setConnect();
        //打开制作图
        PanelManager.Instance.OpenPanel(E_UIPrefab.QuestSignPanel);
    }
}
