using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ui_item_Quest_ScrollBar : UIBase
{
    public Text titletext;
    public GameObject chooselight;
    public GameObject normalLine;
    public GameObject isnewObj;

    public QuestData _data;

    Action<int> onclick;

    public override void initData()
    {
        var btn = GetComponent<Button>();
        btn.onClick.AddListener(() => {
            onclick?.Invoke(_data.guid);
        });
    }

    public void setData(QuestData data,Action<int> clickaction)
    {
        _data = data;
        titletext.text = data._data.title;
        isnewObj.gameObject.SetActive(data.isRed);
        onclick = clickaction;
    }

    public void setchoose(bool ischoose)
    {
        if(ischoose && _data.isRed)
        {
            isnewObj.gameObject.SetActive(false);
            _data.isRed = false;
        }
        chooselight.SetActive(ischoose);
        normalLine.SetActive(!ischoose);
    }
}
