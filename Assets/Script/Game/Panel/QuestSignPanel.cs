using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuestSignPanel : PanelBase
{
    public Button basckground;
    public Button backBtn;

    public ui_item_QuestSignBar[] signList; //所有title
    public GameObject rightpage;    //右侧显示（需要选中
    public Text title;
    public Text describe;
    public Text fromact;
    public Text timelimit;
    public ui_itemNodeSmall[] rewardItem;
    public Text[] rewardText;
    public Button takeQuestBtn; //接任务

    public override void init()
    {
        base.init();
        var list = QuestManager.Instance.getCurQuestSign();
        //设置左侧窗口
        foreach (var i in signList)
            i.gameObject.SetActive(false);
        foreach (var i in list)
        {
            signList[i.signPos].setData(i, onclickLeftTag);
            signList[i.signPos].gameObject.SetActive(true);
        }
        rightpage.SetActive(false);
        takeQuestBtn.onClick.AddListener(takeCurQuest);
        basckground.onClick.AddListener(commonClose);
        backBtn.onClick.AddListener(commonClose);
    }
    //当前选中的任务标签
    ui_item_QuestSignBar curbar;

    //接取任务
    void takeCurQuest()
    {
        PanelManager.Instance.showTips2(ConfigConst.tip_boolQuest_takeQuest, () =>
        {
            QuestManager.Instance.takeQuest(curbar.getData().guid);
            curbar.gameObject.SetActive(false);
            curbar = null;
            rightpage.SetActive(false);
            PanelManager.Instance.showTips3(ConfigConst.tip_boolQuest_takeQuestSuccess);
        });
    }
    //点击事件
    void onclickLeftTag(ui_item_QuestSignBar curbars)
    {//存组件， 显示详细信息
        curbar = curbars;
        var dat = curbar.getData();
        title.text = TranslateConfig.getTranslate(dat._data.title);
        describe.text = TranslateConfig.getTranslate(dat._data.describe);
        fromact.text = TranslateConfig.getTranslate(ConfigConst.txtbar_quest_fromAct) + curbar.getTransName();
        if (dat._data.limitTime > 0)
            timelimit.text = string.Format(TranslateConfig.getTranslate(ConfigConst.txtbar_quest_timelimit2), dat._data.limitTime);
        else
            timelimit.text = TranslateConfig.getTranslate(ConfigConst.txtbar_quest_timelimit3);
        for(int i = 0; i < 4; i++)
        {
            if (i < dat.rewardNum.Count)
            {
                rewardItem[i].gameObject.SetActive(true);
                rewardText[i].gameObject.SetActive(true);
                rewardItem[i].initData(dat.rewardID[i]);
                rewardText[i].text = "x" + dat.rewardNum[i];
            }
            else
            {
                rewardItem[i].gameObject.SetActive(false);
                rewardText[i].gameObject.SetActive(false);
            }  
        }
        rightpage.SetActive(true);
    }

}
