using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class QuestPanel : PanelChildBase
{
    public UITool_ScrollView scrollleft;
    public GameObject clonePrefab;
    public GameObject noQuestText;  //没任务显示

    public GameObject miaoshuObj;   //任务描述父级
    public GameObject scrollObj;
    public Text describe;
    public Text quest_actor;    //委托人
    public Text timeLimit;  //限时文本
    public Text timeLimitNum;   //限时数字
    public Text[] quest_needText;    //需要文本
    public Text[] quest_neednum;

    public GameObject rewardObj;
    public ui_itemNodeSmall[] rewardItems;
    public Text[] rewardItemNum;

    //任务完成或放弃需要找npc

    int curBarGUID;   //当前选中任务显示

    Dictionary<int, ui_item_Quest_ScrollBar> nodelist;  //guid当key

    public override void init()
    {
        base.init();
        nodelist = new Dictionary<int, ui_item_Quest_ScrollBar>();
        scrollleft.initConfig(clonePrefab);
        curBarGUID = 0;
        timeLimit.text = TranslateConfig.getTranslate(ConfigConst.txtbar_quest_timelimit);
        //获取列表
        refreshLeft();
    }


    void refreshLeft()
    {
        scrollleft.recycleAll();    //回收列表
        nodelist.Clear();
        var dat = PlayerManager.Instance.getplayerQuestList();
        if (dat.Count == 0)
        {
            miaoshuObj.SetActive(false);
            scrollObj.SetActive(true);
            rewardObj.SetActive(false);
            noQuestText.SetActive(true);
        }
        else
        {
            miaoshuObj.SetActive(true);
            scrollObj.SetActive(false);
            rewardObj.SetActive(true);
            noQuestText.SetActive(false);
            //左列表
            foreach (var i in dat)
            {
                if (curBarGUID == 0)
                    curBarGUID = i.guid;
                nodelist[i.guid] = scrollleft.addItemDefault().GetComponent<ui_item_Quest_ScrollBar>();
                nodelist[i.guid].setData(i, onclickTag);
                nodelist[i.guid].setchoose(curBarGUID == i.guid);
            }
            scrollleft.reCalculateHeigh();
            resetPageMessage();
        }
    }
    //重置详情界面
    void resetPageMessage()
    {
        var dat = nodelist[curBarGUID]._data;
        var pday = PlayerManager.Instance.GetPlayerData().days;
        describe.text = TranslateConfig.getTranslate(dat._data.describe);
        //发布人
        if (dat._data.questType == (int)QUEST_TYPE.主动提交 || dat.npcid==0)
            quest_actor.gameObject.SetActive(false);
        else
        {
            quest_actor.gameObject.SetActive(true);
            quest_actor.text = TranslateConfig.getTranslate(ConfigConst.txtbar_quest_fromAct) + TranslateConfig.getTranslate(NpcManager.Instance.getNpc(dat.npcid).sname);
        }
        //限时
        if (dat._data.limitTime == 0)
            timeLimit.gameObject.SetActive(false);
        else
        {
            timeLimit.gameObject.SetActive(true);
            timeLimitNum.color = ConfigConst.color_normalBlack;
            int gap = dat._data.limitTime - (PlayerManager.Instance.GetPlayerData().days - dat.createDay);
            if (gap == 0)
                timeLimitNum.text = TranslateConfig.getTranslate(ConfigConst.txtbar_quest_timeNow);
            else if (gap > 0)
                timeLimitNum.text = string.Format(TranslateConfig.getTranslate(ConfigConst.txtbar_quest_timeNum), gap);
            else if (gap == -1)
            {
                timeLimitNum.color = ConfigConst.color_red_undo;
                timeLimitNum.text = TranslateConfig.getTranslate(ConfigConst.txtbar_quest_timeYest);
            }
            else
            {
                timeLimitNum.color = ConfigConst.color_red_undo;
                timeLimitNum.text = string.Format(TranslateConfig.getTranslate(ConfigConst.txtbar_quest_timeLateNum), gap);
            }
        }
        BagData ndata = null;
        //任务需求
        for(int i = 0; i < 4; i++)
        {
            if (i < dat.needNum.Count)
            {
                quest_needText[i].gameObject.SetActive(true);
                switch (dat._data.questType)
                {
                    case (int)QUEST_TYPE.交谈:
                        quest_needText[i].text = TranslateConfig.getTranslate(NpcManager.Instance.getNpc(dat.needID[i]).sname);
                        checkAndSetQuestChildNumBar(dat.needNum[i], dat.compCounts[i], quest_neednum[i]);
                        break;              
                    case (int)QUEST_TYPE.获得:
                        quest_needText[i].text = TranslateConfig.getTranslate(Config_t_Item.getOne(dat.needID[i]).sname);
                        ndata = BagManager.Instance.getBagItemByID(dat.needID[i]);
                        checkAndSetQuestChildNumBar(dat.needNum[i], ndata == null ? 0 : ndata.num, quest_neednum[i]);
                        break;
                    case (int)QUEST_TYPE.战斗:
                        quest_needText[i].text = TranslateConfig.getTranslate(Config_t_Enemy.getOne(dat.needID[i]).sname);
                        checkAndSetQuestChildNumBar(dat.needNum[i], dat.compCounts[i], quest_neednum[i]);
                        break;
                    case (int)QUEST_TYPE.行动:
                        //行动需要特殊配字段
                        break;
                    case (int)QUEST_TYPE.主动提交:
                        quest_needText[i].text = TranslateConfig.getTranslate(NpcManager.Instance.getNpc(dat.needID[i]).sname);
                        checkAndSetQuestChildNumBar(dat.needNum[i], dat.compCounts[i], quest_neednum[i]);
                        break;
                    case (int)QUEST_TYPE.特殊触发类型:
                        quest_needText[i].text = TranslateConfig.getTranslate(Config_t_Item.getOne(dat.needID[i]).sname);
                        checkAndSetQuestChildNumBar(dat.needNum[i], dat.compCounts[i], quest_neednum[i]);
                        break;
                    default:
                        quest_needText[i].gameObject.SetActive(false);  //正常不会走
                        break;
                }
            }
            else
                quest_needText[i].gameObject.SetActive(false);
        }
        //奖励
        for(int i = 0; i < 4; i++)
        {
            if (i < dat.rewardNum.Count)
            {
                rewardItems[i].gameObject.SetActive(true);
                rewardItemNum[i].gameObject.SetActive(true);
                rewardItems[i].initData(dat.rewardID[i]);//点击事件没加 视情况
                rewardItemNum[i].text = "x" + dat.rewardNum[i];
            }
            else
            {
                rewardItems[i].gameObject.SetActive(false);
                rewardItemNum[i].gameObject.SetActive(false);
            }

        }

    }
    //显示任务子项完成情况（带变色
    void checkAndSetQuestChildNumBar(int need,int now,Text txtbar)
    {
        txtbar.text = Mathf.Min(need, now) + "/" + need;
        if (now >= need)
            txtbar.color = ConfigConst.color_green_complete;
        else
            txtbar.color = ConfigConst.color_normalBlack;
    }

    //左标签子项点击 切换任务详情事件
    void onclickTag(int clickguid)
    {
        if (curBarGUID == clickguid) return;
        nodelist[curBarGUID].setchoose(false);
        nodelist[clickguid].setchoose(true);
        curBarGUID = clickguid;
        resetPageMessage();
    }
}
