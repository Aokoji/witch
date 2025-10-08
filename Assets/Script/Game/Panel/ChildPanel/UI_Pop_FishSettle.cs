using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Pop_FishSettle : UIBase
{
    public ui_itemNodeSmall itemnode;
    public Text context;
    public Button compBtn;

    public void initData(Action callback)
    {
        compBtn.onClick.AddListener(() => { callback?.Invoke(); });
    }

    public void showPop(int itemid)
    {
        if (itemid == 0)
        {
            itemnode.gameObject.SetActive(false);
            context.text = "”„Õ—π≥¡À";
        }
        else
        {
            itemnode.initData(itemid);
            context.text = "≥…π¶£°";
            itemnode.gameObject.SetActive(true);
        }
        gameObject.SetActive(true);
    }
}
