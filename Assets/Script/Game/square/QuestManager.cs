using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;
using static UnityEngine.Networking.UnityWebRequest;

public class QuestManager : CSingel<QuestManager>
{
    public List<QuestData> curQuestAliveList;  //当前存在任务    任务id，npcid
    Dictionary<int, QuestData> curNpcQuestDic;    //npc专属任务

    Dictionary<int, List<int>> allTypeQuestList;    //工坊等级012345  

    List<int> signEmptyPos; //板子上空位置
    List<int[]> questRandLevel;//012345 任务随机概率  和等级挂钩   常数
    //任务刷新规则
    //每周一会刷新2-6个委托12421概率，每次刷新必有1个升阶隐藏任务。   村民个人任务为单独，每3天出一个，不属于普通任务，属于支线任务好感0-8会刷出当前好感等级任务。468星会有特殊任务判断
    //每1-3天刷一个村民任务532   刷新时会检测必要药剂任务。初始会刷新两个
    int lastcreate; //最后一次创建是几天前
    int[] randCreateQuest = { 3,8,10};
    public void initData()
    {
        questRandLevel = new List<int[]>() {
            new int[] { 10, 0, 0, 0, 0, 0 },
            new int[] { 4, 6, 0, 0, 0, 0 },
            new int[] { 2, 3, 5, 0, 0, 0 },
            new int[] { 2, 2, 2, 4, 0, 0 },
            new int[] { 1, 1, 2, 2, 4, 0 },
            new int[] { 1, 1, 1, 2, 2, 3 },
        };
        curQuestAliveList = GameManager.Instance.getconfig().questAliveList;
        lastcreate = GameManager.Instance.getconfig().lastQuestDay;
        signEmptyPos = new List<int>() { 0, 1, 2, 3, 4, 5 };
        foreach (var i in curQuestAliveList)
            signEmptyPos.Remove(i.signPos);
        allTypeQuestList = new Dictionary<int, List<int>>();
        setDataList();
        //注册事件
        EventAction.Instance.AddEventGather<int, int, bool>(eventType.all_GetSthAction_IIB, onget);
        EventAction.Instance.AddEventGather<int>(eventType.all_KillEnemyAction_I, onkill);
        EventAction.Instance.AddEventGather(eventType.newDay, onNewDay);
        EventAction.Instance.AddEventGather(eventType.gameLoadSuccess, onNewDay);
        EventAction.Instance.AddEventGather<int>(eventType.all_GetTrustNumFinal, trustListener);
        EventAction.Instance.AddEventGather<int>(eventType.all_LearnedMagic_I, magicListener);
        if (PlayerManager.Instance.GetPlayerData().days == 1)
        {//创建存档时创建两个任务
            curQuestAliveList.Clear();
            setNewQuestNromal();
            setNewQuestNromal();
        }
    }
    void setDataList()
    {
        //整理任务分级
        var dat = Config_t_Quest._data;
        foreach(var i in dat)
        {
            if (!i.Value.isSign) continue;
            if (!allTypeQuestList.ContainsKey(i.Value.questLevel))
                allTypeQuestList[i.Value.questLevel] = new List<int>();
            allTypeQuestList[i.Value.questLevel].Add(i.Key);
        }
    }
    public List<QuestData> getCurQuestSign() { return curQuestAliveList; }   //获取当前任务列表
    public QuestData getTakingQuest(int guid) { 
        var dat = PlayerManager.Instance.getplayerQuestList();
        foreach (var i in dat)
            if (i.guid == guid)
                return i;
        return null;
    }

    void setNewQuestNromal()
    {//设置告示板任务
        var list = allTypeQuestList[PlayerManager.Instance.GetPlayerData().workShopLevel];
        int gid = GameManager.Instance.getconfig_questGUID();
        int mainrank = PlayerManager.Instance.GetPlayerData().mainQuestID;  //
        int randid;
        //随出来一个任务id
        List<int> canOpenQuestList = new List<int>();
        foreach(var i in list)
        {
            if (Config_t_Quest.getOne(i).questWeight <= mainrank)
                canOpenQuestList.Add(i);
        }
        randid = canOpenQuestList[Random.Range(0, canOpenQuestList.Count)];
        var quest = new QuestData(gid, randid);
        //判断发布人
        if (quest._data.npcid == 0)
            quest.npcid = NpcManager.Instance.getRandomNpcID();
        else
            quest.npcid = quest._data.npcid;
        //设置日期
        quest.createDay = PlayerManager.Instance.GetPlayerData().days;
        //设置告示板上位置
        quest.signPos = signEmptyPos[Random.Range(0, signEmptyPos.Count)];
        signEmptyPos.Remove(quest.signPos);
        curQuestAliveList.Add(quest);
    }

    #region 监听部分
    void onkill(int id)
    {
        var dat = PlayerManager.Instance.getplayerQuestList();
        foreach (var i in dat)
        {
            if (i._data.questType == (int)QUEST_TYPE.战斗)
            {
                for(int k = 0; k < i.needID.Count; k++)
                {
                    if (id == i.needID[k])
                    {
                        i.compCounts[k]++;
                        if (i.compCounts[k] > i.needNum[k])
                            i.compCounts[k] = i.needNum[k];
                        break;
                    }
                }
            }
        }
    }
    void onget(int id,int num,bool n)
    {
        var dat = PlayerManager.Instance.getplayerQuestList();
        foreach (var i in dat)
        {
            if (i._data.questType == (int)QUEST_TYPE.获得)
            {
                for(int k=0;k<i.needID.Count;k++)
                    if (id == i.needID[k])
                    {
                        var item = BagManager.Instance.getBagItemByID(id);
                        if (item != null)
                            i.compCounts[k] = item.num;
                        else
                            i.compCounts[k] = 0;
                        break;
                    }
            }
        }
    }
    void onNewDay()
    {
        var data = PlayerManager.Instance.GetPlayerData();
        #region 每日任务板检测
        //检测现有日期
        for (int i = curQuestAliveList.Count - 1; i >= 0; i--)
        {
            if (curQuestAliveList[i]._data.limitTime > 0)//有限制时间
            {
                if (data.days - curQuestAliveList[i].createDay <= curQuestAliveList[i]._data.limitTime)//最后一天不能做，直接刷掉
                {
                    signEmptyPos.Add(curQuestAliveList[i].signPos);
                    curQuestAliveList.RemoveAt(i);
                }
            }
        }
        //检测任务是否上限
        if (curQuestAliveList.Count >= 6)
        {
            lastcreate++;
        }
        else
        {
            //判断隔断天数
            if (lastcreate >= 2)
            {
                setNewQuestNromal();
                lastcreate = 0;
            }
            else
            {
                int rand = Random.Range(1, 10);
                if (rand <= randCreateQuest[lastcreate])
                {
                    setNewQuestNromal();
                    lastcreate = 0;
                }
                else
                    lastcreate++;
            }
        }
        #endregion
        #region 每天新 任务触发检测
        if(data.plotTrade_activeQuestDay>0 && data.plotTrade_activeQuestDay == data.days)
        {//第二节起点任务分发 商队来访
            //+++写触发条件
            takeMainQuest();    //自动推进主线
        }
        if(data.mainQuestID==18 && data.isRolanCurfew)
        {//罗兰第二天
            data.isRolanCurfew = false;
            questMainSubmit();
        }
        //雕像任务
        if (data.plot_recoverDS)
        {
            if (!data.plot_recoverDSCreate)
            {
                if (curQuestAliveList.Count == 6)
                {
                    signEmptyPos.Add(curQuestAliveList[0].signPos);
                    curQuestAliveList.RemoveAt(0);
                }
                int gid = GameManager.Instance.getconfig_questGUID();
                var quest = new QuestData(gid, 56);//自定任务（修缮雕像
                quest.npcid = quest._data.npcid;
                quest.createDay = PlayerManager.Instance.GetPlayerData().days;
                quest.signPos = signEmptyPos[Random.Range(0, signEmptyPos.Count)];
                signEmptyPos.Remove(quest.signPos);
                curQuestAliveList.Add(quest);
                data.plot_recoverDSCreate = true;
            }
        }
        if (data.mainQuestID == 24) quickFinishMainQuest(); //次日领取徽章 
        if(data.mainQuestID==39) questMainSubmit(); //村庄入侵结束，询问情况

        #endregion

    }
    //声望满足数值触发任务监听
    void trustListener(int tnum)
    {
        var p = PlayerManager.Instance.GetPlayerData();
        foreach (var i in p.questList)
        {
            if (i._data.istrustCheck)
            {
                if (i.needNum[0] <= tnum)
                {//满足
                    if (i._data.id == 17)
                    {//100声望任务  
                        questCompleteSubmit(i);
                        //触发明天商队
                        var pdata = PlayerManager.Instance.GetPlayerData();
                        pdata.isOpenPlot1Trade = pdata.days + 1;
                        pdata.plotTrade_activeQuestDay = pdata.days + 3;
                    }
                    if (i._data.id == 18)
                    {//200声望升级任务    （不一定有

                    }
                }
                break;//理论上只有一个check
            }
        }
        if(PlayerManager.Instance.getTrustFull() && p.workShopLevel==0)
            p.owlRate.Add(3);
    }
    //监听学习法术成功（学习到的法术
    void magicListener(int id)
    {
        var p = PlayerManager.Instance.getplayerQuestList();
        foreach(var i in p)
        {
            if (i._data.id == 27 && i.needID[0] == id)
            {
                //PanelManager.Instance.getheader().addQuestWillTip();
                i.compCounts[0] = 1;
                PanelManager.Instance.getheader().addQuestWillTip(TranslateConfig.getTranslate(i._data.title), 1);//任务完成
                questCompleteSubmit(i);
                return; //有提交动作，一定要return掉
            }
        }
    }
    void ontalkQuest(int npcid)
    {

    }
    #endregion

    #region 功能部分

    //放弃任务
    public void giveupQuest(int guid)
    {
        PlayerManager.Instance.giveUpQuest(guid);
    }
    //接取任务(任务面板
    public void takeQuest(int gid)
    {
        //检查任务板
        for (int i = 0; i < curQuestAliveList.Count; i++)
        {
            if (curQuestAliveList[i].guid == gid)
            {
                PlayerManager.Instance.takenQuest(curQuestAliveList[i]);
                signEmptyPos.Add(curQuestAliveList[i].signPos);
                curQuestAliveList.RemoveAt(i);
                return;
            }
        }
    }
    //主动接任务（特定id
    public void takeActiveQuest(int questid)
    {
        int gid = GameManager.Instance.getconfig_questGUID();
        var quest = new QuestData(gid, questid);
        //特殊任务一般固定发布人
        quest.npcid = quest._data.npcid;
        quest.createDay = PlayerManager.Instance.GetPlayerData().days;
        quest.isRed = true;
        //主动任务，检查是否是个人任务
        NpcManager.Instance.checkSelfQuestAndConfirm(questid,quest.npcid);
        checkTakeQuestState(quest);
        //接受任务
        PlayerManager.Instance.takenQuest(quest, true);
        PanelManager.Instance.getheader().addQuestWillTip(TranslateConfig.getTranslate(ConfigConst.txtQuestTipHeader) + TranslateConfig.getTranslate(quest._data.title));

    }
    public void takeSpecialQuest(int id)
    {
        //赋予gid
    }
    public void takeMainQuest(int nextmain = 0)
    {
        //主线任务接取
        var dat = PlayerManager.Instance.GetPlayerData();
        int mainindex = dat.mainQuestID;
        if (nextmain == 0)
            mainindex++;
        else
            mainindex = nextmain;
        int gid = GameManager.Instance.getconfig_questGUID();
        QuestData q = new QuestData(gid, Config_t_QuestMain.getOne(mainindex).tableID);
        q.isRed = true;
        q.npcid = q._data.npcid;
        dat.mainQuestID = mainindex;
        checkTakeQuestState(q);
        PlayerManager.Instance.takenQuest(q, true, true);
        PanelManager.Instance.getheader().addQuestWillTip(TranslateConfig.getTranslate(ConfigConst.txtQuestTipHeader) + TranslateConfig.getTranslate(q._data.title));
    }
    //检测当前任务完成状态（初次检测   //针对物品收集
    void checkTakeQuestState(QuestData quest)
    {
        if (quest._data.questType == (int)QUEST_TYPE.获得)
        {
            for(int i = 0; i < quest.needID.Count; i++)
            {
                var aa = BagManager.Instance.getBagItemByID(quest.needID[i]);
                if (aa != null)
                    quest.compCounts[i] = aa.num;
                else
                    quest.compCounts[i] = 0;
            }
        }
    }


    //主动的任务提交*****true成功*****                                                 ****    任务提交    ****
    public bool questCompleteSubmit(QuestData que)
    {
        //检查包满情况
        if (que.rewardID.Count > 0)
        {
            if (BagManager.Instance.getbagResidue() < que.rewardID.Count)
            {
                Debug.LogError("包满了返回任务");
                return false;
            }
        }
        //获取奖励，告知header提示
        for(int i = 0; i < que.rewardID.Count; i++)
        {
            BagManager.Instance.getItemBag(que.rewardID[i], que.rewardNum[i], true, false);
        }
        PlayerManager.Instance.questSubmit(que);
        //判断主线是否自动接取
        if (que._data.isMain)
        {
            //判断是否还有下一个主线
            if (playerMainQuestCheckNext())
            {
                takeMainQuest();
            }
            else
                PlayerManager.Instance.GetPlayerData().ismainComplete = true;
        }
        return true;
    }
    //快捷提交主线（特殊渠道用）
    public void questMainSubmit()
    {
        var dat = PlayerManager.Instance.getplayerQuestList();
        foreach (var i in dat)
            if (i._data.isMain)
            {
                questCompleteSubmit(i);
                break;
            }
    }
    //快捷标识特殊类型主线完成标识（只完成不提交）
    public bool quickFinishMainQuest()
    {
        var dat = PlayerManager.Instance.getplayerQuestList();
        foreach (var i in dat)
            if (i._data.isMain)
            {
                i.isfinish = true;
                return true;
            }
        return false;
    }
    bool testComplete;//后门
    public void setDoor() { testComplete = true; }
    //检查任务完成（包括新内容
    public bool checkQuestComplete(QuestData q, int npcid = 0)
    {
#if UNITY_EDITOR
        if (testComplete)
        {
            testComplete = false;
            return true;
        }
#endif
        //提交时间检查
        if (q._data.timelimit > 0 && q._data.timelimit < BoxManager.Instance.getTimeNow_Float())
            if (!GameManager.istest)
                return false;
            else
                Debug.Log("不符合时间完成");
        if (npcid != 0 && q._data.questType == (int)QUEST_TYPE.主动提交 && npcid == q.needID[0])
            return true;
        for (int i = 0; i < q.needNum.Count; i++)
        {
            if (q.needNum[i] > q.compCounts[i])
                return false;
        }
        return true;
    }

    #endregion
    public void saveQuestBar()
    {//存档用
        GameManager.Instance.getconfig().questAliveList = curQuestAliveList;
    }

    #region     主线接受判定相关
    /// <summary>
    /// 判断下一个主线是否可接取
    /// </summary>
    public bool playerMainQuestCheckNext()
    {
        int mainindex = PlayerManager.Instance.GetPlayerData().mainQuestID;
        var pdata = PlayerManager.Instance.GetPlayerData();
        if (mainindex < 6)
        { //初入村庄事件
            if (mainindex == 1)
            {
                //解锁手札
                pdata.ishaveBadge = true;
                pdata.isnewOpenBadge = true;
                pdata.isnewOpenNotes = true;
                pdata.owlRate.Add(1);   //使魔给魔法石
                //给与学习魔法的任务
                PlayerManager.Instance.learnedMagicScroll(11);
            }
            if (mainindex == 5)
            {//自动接取教程任务
                int gid = GameManager.Instance.getconfig_questGUID();
                var quest = new QuestData(gid, 1);
                quest.npcid = quest._data.npcid;
                PlayerManager.Instance.takenQuest(quest, true);
                gid = GameManager.Instance.getconfig_questGUID();
                quest = new QuestData(gid, 2);
                quest.npcid = quest._data.npcid;
                PlayerManager.Instance.takenQuest(quest, true);
                gid = GameManager.Instance.getconfig_questGUID();
                quest = new QuestData(gid, 5);
                quest.npcid = quest._data.npcid;
                PlayerManager.Instance.takenQuest(quest, true);
                pdata.owlRate.Add(2);   //使魔科普声望。
            }
            return true;
        }
        else if (mainindex == 7)
        {
            if(pdata.isfoundTobin)
                pdata.mainQuestID = 9;
            return true;
        }
        else if (mainindex >= 8 && mainindex <= 20) return true; //第二节剧情顺延   15为暂断
        else if (mainindex == 21)
        {//雕像任务
            bool created = pdata.plot_recoverDS;
            Debug.Log(created);
            if(!created)
                pdata.plot_recoverDS = true;   //开启任务板检测事件
            else
            {
                pdata.plot_recoverDS = false;
                return true;
            }
        }
        else if (mainindex >= 22 && mainindex < 24) return true; //修雕像，领徽章
        else if (mainindex == 24)
        {//领取徽章事件（升级+++
            pdata.plot_brokeBarDay = pdata.days + 1;
        }
        else if (mainindex >= 25 && mainindex < 29) return true; //围栏破损修玩偶
        else if (mainindex >= 30 && mainindex < 31) return true; //修桥
        else if (mainindex == 31)
        {//记录修桥
            pdata.plot_recoverBridgeDay = pdata.days + 2;
        }
        else if (mainindex >= 32 && mainindex < 34) return true; //修猎人房
        else if (mainindex == 34)
        {//建小屋
            pdata.plot_buildHunterHouseDay = pdata.days + 2;
        }
        else if (mainindex == 35) return true;//回访猎人
        else if(mainindex==36)//倒计时
            pdata.plot_wolfInvasionDay = pdata.days + 2;
        else if (mainindex == 38)
        {//入侵结束，回去休息
            pdata.plot_Invasion_isClearEnemy = false;
            MapManager.Instance.setMapUnLock();
            return true;
        }
        else if (mainindex >= 37 && mainindex < 42) return true; //入侵
        return false;
    }
    #endregion

    public enum questSpecialAct
    {

    }
}

