using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//任务公告板的字条组件，只显示委托人
public class ui_item_QuestSignBar : UIBase
{
    public Text title;
    public Image paperIcon; //字条样式，难度不一样纸也不一样
    public GameObject[] starChildsLevel;
    public GameObject unknowLevel;

    QuestData _data;
    public QuestData getData() { return _data; }
    string transName;
    public string getTransName() { return transName; }

    public void setData(QuestData dat,Action<ui_item_QuestSignBar> click)
    {
        unknowLevel.SetActive(false);
        _data = dat;
        transName = Config_t_Npc.getOne(dat.npcid).sname;
        title.text = string.Format(TranslateConfig.getTranslate(ConfigConst.txtBar_questsign_fromNpc), TranslateConfig.getTranslate(transName));
        if (dat._data.questLevel == 5) { unknowLevel.SetActive(true); }
        for(int i = 0; i < starChildsLevel.Length; i++)
        {
            if(dat._data.questLevel == 5)
            {
                starChildsLevel[i].SetActive(false);
                continue;
            }
            if (i <= dat._data.questLevel)
                starChildsLevel[i].SetActive(true);
            else
                starChildsLevel[i].SetActive(false);
        }
        paperIcon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "questSign" + dat._data.questLevel);
        //只set一次
        GetComponent<Button>().onClick.AddListener(() => { click?.Invoke(this); });
    }
}
