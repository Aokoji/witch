using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Map_Box : Map_Connect
{
    bool openbox;


    public override void setConnect()
    {
        base.setConnect();
        //´ò¿ªÏä×Ó
        PanelManager.Instance.OpenPanel(E_UIPrefab.BoxPanel);
    }
}
