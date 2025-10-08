using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TipPop4 : TipsBase
{
    public Button confirm;
    public UITool_ScrollView scroll;
    public GameObject prefab;

    public override void sinit()
    {
        confirm.onClick.AddListener(confirmEvent);
        scroll.initConfig(prefab);
    }
    public override void playTip4(List<int> items, string str, Action callbac)
    {
        callback = callbac;
        scroll.recycleAll();
        foreach (var i in items)
            scroll.addItemDefault().GetComponent<ui_itemNodeSmall>().initData(i);
        scroll.reCalculateHeigh();
        context.text = str;
        AnimationTool.playAnimation(gameObject, "showtip2", false, () => { allowClick = true; });
    }
    void confirmEvent()
    {
        if (!allowClick) return;
        allowClick = false;
        callback?.Invoke();
        close();
    }
    void close()
    {
        callback = null;
        callback2 = null;
        gameObject.SetActive(false);
    }
}
