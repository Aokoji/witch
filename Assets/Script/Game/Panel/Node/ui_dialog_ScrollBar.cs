using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ui_dialog_ScrollBar : UIBase
{
    public Text context;

    Action<PlotPanel.dialogMessData> callback;  //正常多选项回调
    Action willaction;  //特殊情况回调
    PlotPanel.dialogMessData _data;
    public override void initData()
    {
        GetComponent<Button>().onClick.AddListener(clickaction);
    }

    public void setData(PlotPanel.dialogMessData dat,Action<PlotPanel.dialogMessData> act)
    {
        callback = act;
        willaction = null;
        _data = dat;
        context.text = TranslateConfig.getTranslate(dat.title);
    }
    //bool类型回调
    public void setData2(string dat, Action act)
    {
        willaction = act;
        callback = null;
        _data = null;
        context.text = TranslateConfig.getTranslate(dat);
    }

    void clickaction()
    {
        callback?.Invoke(_data);
        willaction?.Invoke();
    }
}
