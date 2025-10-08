using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcNormalData : BaseData
{
    public int npcid;
    public t_Npc _data;

    Dictionary<int, List<t_NpcLife>> allLife;
    Dictionary<int, List<int>> restDay; //四季的休息日
    List<int> talkNormalPool;        //普通对话词条
    List<int> talkNoddingPool;
    List<int> talkFamiliarPool;
    List<int> talkIntimatePool;
    List<string> talkFrontList;    //短招呼随机
    List<int> giftFavorList;    //礼物列表
    List<int> giftNormalList;
    NpcSaveData configdata;     //可存储数据！！
    int quest4ID;
    int quest6ID;
    int quest8ID;

    bool isgift;
    bool istalked;
    int curFavorLevel;
    t_NpcLife curlife;//暂存当前行为

    int todayTalkID; //今天的闲聊内容，每日更新
    public int getTodayTalkID() { 
        //特殊情况
        if(npcid==14 && curlife.id==1 && !PlayerManager.Instance.GetPlayerData().isgetFishRod)
            if (!BagManager.Instance.getbagFull())
            {
                PlayerManager.Instance.GetPlayerData().isgetFishRod = true;
                return ConfigConst.npcTalk_fishRodPlotID;
            }
        return todayTalkID;
    }
    public bool giftCheck() { return isgift; }
    public void setTalked() {
        if (istalked) return;
        istalked = true;
        //每日对话
        addFavor(ConfigConst.npcTalkFavor);
    }
    //加好感（兼顾 更改对话，解锁任务
    void addFavor(int num)
    {
        if (curFavorLevel == 4 && !configdata.star4quest) return;
        if (curFavorLevel == 6 && !configdata.star6quest) return;
        if (curFavorLevel == 8 && !configdata.star8quest) return;

        int numf = configdata.favor + num;
        int laterRank = 0;
        //检查应不应该加
        for (int i = 0; i < ConfigConst.npcFavorLevel.Length; i++)
        {
            if (numf >= ConfigConst.npcFavorLevel[i])
                laterRank = i;
            else
                break;
        }
        if (laterRank > curFavorLevel)
        {
            configdata.favor = numf;
            if (laterRank == 1)
                todayTalkID = talkNoddingPool[Random.Range(0, talkNoddingPool.Count)];
            //说明升级
            if (laterRank == 4)
            {
                configdata.favor = ConfigConst.npcFavorLevel[4];
                todayTalkID = talkFamiliarPool[Random.Range(0, talkFamiliarPool.Count)];
            }
            if (laterRank == 6)
                configdata.favor = ConfigConst.npcFavorLevel[6];
            if (laterRank == 8)
            {
                configdata.favor = ConfigConst.npcFavorLevel[8];
                todayTalkID = talkIntimatePool[Random.Range(0, talkIntimatePool.Count)];
            }
            curFavorLevel = laterRank;
        }
        else
        {
            //判断加不加（同级任务
            if (curFavorLevel == 4 && configdata.star4quest)
                configdata.favor = numf;
            else if (curFavorLevel == 6 && configdata.star6quest)
                configdata.favor = numf;
            else if (curFavorLevel == 8 && configdata.star8quest)
                configdata.favor = numf;
        }
        
    }
    //检查好感任务到哪 0没有
    public int checkFavorLevelQuest()
    {
        if (curFavorLevel == 4 && !configdata.star4quest) return quest4ID;
        if (curFavorLevel == 6 && !configdata.star6quest) return quest6ID;
        if (curFavorLevel == 8 && !configdata.star8quest) return quest8ID;
        return 0;
    }

    public NpcSaveData getConfig() { return configdata; }
    public void takenSelfQuest() { configdata.needQuest = 0; }
    public NpcNormalData(NpcSaveData dat)
    {
        configdata = dat;
        npcid = dat.npcid;
        initdata();
    }

    public void setNewDay()
    {
        isgift = false;
        istalked = false;
        if (curFavorLevel == 0)
            todayTalkID = talkNormalPool[Random.Range(0, talkNormalPool.Count)];
        else if (curFavorLevel < 4)
            todayTalkID = talkNoddingPool[Random.Range(0, talkNoddingPool.Count)];
        else if (curFavorLevel < 8)
            todayTalkID = talkFamiliarPool[Random.Range(0, talkFamiliarPool.Count)];
        else
            todayTalkID = talkIntimatePool[Random.Range(0, talkIntimatePool.Count)];
    }
    public int getNewGift(int giftid)
    {
        isgift = true;
        if (giftNormalList.Contains(giftid))
        {
            addFavor(ConfigConst.npcGiftGreatFavor);
            return _data.giftTalkGreat;
        }
        if (giftNormalList.Contains(giftid))
        {
            addFavor(ConfigConst.npcGiftNormalFavor);
            return _data.giftTalkNromal;
        }
        addFavor(ConfigConst.npcTalkFavor);
        return _data.giftTalkOther;
    }
    //获取精确对应时间的行为
    public t_NpcLife getTimeChangedLife(int season, int week, float time)
    {
        t_NpcLife a = null;
        int lifeid = getLifeDay(season, week);
        foreach (var i in allLife[lifeid])
        {
            if (i.actTime == time)
                a = i;
            if (i.actTime > time)
                break;
        }
        return a;
    }
    //获取该时间最近的行为（包括特殊情况+++
    public t_NpcLife getDateLife(int season,int week,float time)
    {
        t_NpcLife a = getSpecialStateLife(season, week, time);
        //一般情况(无特殊行为
        if (a == null) 
        {
            int lifeid = getLifeDay(season, week);
            foreach (var i in allLife[lifeid])
            {
                if (a == null)
                {
                    a = i;
                }
                if (i.actTime > time)
                    break;
                if (i.actTime > a.actTime)
                {
                    a = i;
                }
            }
        }
        return a;
    }
    int getLifeDay(int season, int week)
    {
        int lifeid = 0;
        if (restDay[season].Contains(week))
        {
            //休息日
            switch (season)
            {
                case 1: lifeid = _data.indexSpringRest; break;
                case 2: lifeid = _data.indexSummerRest; break;
                case 3: lifeid = _data.indexApirRest; break;
                case 4: lifeid = _data.indexWinterRest; break;
                default: break;
            }
        }
        else
        {
            switch (season)
            {
                case 1: lifeid = _data.indexSpringWork; break;
                case 2: lifeid = _data.indexSummerWork; break;
                case 3: lifeid = _data.indexApirWork; break;
                case 4: lifeid = _data.indexWinterWork; break;
                default: break;
            }
        }
        return lifeid;
    }

    //获取交谈id
    public string getFrontPlot()
    {
        return talkFrontList[Random.Range(0, talkFrontList.Count)];
    }

    public override void initdata()
    {
        base.initdata();
        if (npcid == 0) return;
        _data = Config_t_Npc.getOne(npcid);
        allLife = new Dictionary<int, List<t_NpcLife>>();
        var str = _data.restSeason.Split('#');
        restDay = new Dictionary<int, List<int>>();
        for(int i = 1; i <= 4; i++)
        {
            restDay[i] = new List<int>();
            if (str[i - 1] == "0") continue;
            var spday = str[i - 1].Split('|');
            foreach (var k in spday)
                restDay[i].Add(int.Parse(k));
        }
        if (GameManager.isMaxFavor)
            configdata.favor = 1001;
        //招呼初始化
        talkFrontList = new List<string>();
        str = _data.talkFront.Split('|');
        foreach (var i in str)
            talkFrontList.Add(i);
        //初始化对话池
        talkNormalPool = new List<int>();
        talkNoddingPool = new List<int>();
        talkFamiliarPool = new List<int>();
        talkIntimatePool = new List<int>();
        str = _data.talkNormal.Split('#');
        for (int i = 0; i < str.Length; i++)
        {
            var sp = str[i].Split('|');
            foreach (var k in sp)
            {
                if (i == 0)
                    talkNormalPool.Add(int.Parse(k));
                if (i == 1)
                    talkNoddingPool.Add(int.Parse(k));
                if (i == 2)
                    talkFamiliarPool.Add(int.Parse(k));
                if (i == 3)
                    talkIntimatePool.Add(int.Parse(k));
            }
        }
        //计算好感度等级
        for(int i=0;i<ConfigConst.npcFavorLevel.Length;i++)
        {
            if (configdata.favor >= ConfigConst.npcFavorLevel[i])
                curFavorLevel = i;
            else
                break;
        }
        //初始化礼物表
        giftFavorList = new List<int>();
        giftNormalList = new List<int>();
        str = _data.giftGreat.Split('|');
        foreach (var i in str)
            giftFavorList.Add(int.Parse(i));
        str= _data.giftNormal.Split('|');
        foreach (var i in str)
            giftNormalList.Add(int.Parse(i));
        //等级任务初始化
        str = _data.favorQuestNormal.Split('|');
        quest4ID = int.Parse(str[0]);
        quest6ID = int.Parse(str[1]);
        quest8ID = int.Parse(str[2]);
        setNewDay();
    }
    public void addLife(List<t_NpcLife> life)
    {
        if(!allLife.ContainsKey(life[0].actid))
            allLife.Add(life[0].actid,life);
    }

    //manager检测状态时，特殊检测是否在特殊行为中，例如主线限制或是节日      
    t_NpcLife getSpecialStateLife(int season, int week, float time)
    {
        int pmainID = PlayerManager.Instance.GetPlayerData().mainQuestID;
        var pdata = PlayerManager.Instance.GetPlayerData();
        int timex= BoxManager.Instance.getTimeNow().x;
        int plotid = 0; //当天行为（固定
        switch (npcid)
        {
            case 1:
                if (pmainID == 7 || pmainID == 8 || pmainID == 9)
                    plotid = 10004; //公告板等待
                if (pmainID == 17 && pdata.isRolanCurfew)
                    plotid = 10005;
                break;
            case 4: 
                if(pmainID>=7 && pmainID <= 16)//罗兰异常行为
                {//异常行为1
                    if (timex >= 13 && timex < 16)
                        plotid = 10006;
                    else if(timex >= 16)
                        plotid = 10007;
                }
                if(pmainID==17)//失踪(特殊物体代替人物）
                    plotid = 10003;
                break;
            case 5:
                if (pmainID == 17 && pdata.isRolanCurfew)
                    plotid = 10009; //梅芙照顾罗兰
                break;
            case 8: // 托宾
                if ((pmainID == 7 || pmainID == 8) && !pdata.isfoundTobin)
                    plotid = 10003;
                break;
            case 10:    //奥森
                if (pmainID >= 24 && pmainID<=29)   //围栏损坏看守
                {
                    if (pdata.plot_brokeBarDay > 0 && pdata.plot_brokeBarDay <= pdata.days)
                    {
                        if (timex < 18)
                            plotid = 10010; //看栅栏
                        else
                            plotid = 10011; //回去
                    }
                }
                break;
            case 11:
                if (pmainID >= 24 && pmainID <= 29)   //围栏损坏看守
                    if (pdata.plot_brokeBarDay > 0 && pdata.plot_brokeBarDay <= pdata.days)
                        plotid = 10012;
                break;
            case 12:
                if (pmainID <= 4)
                {//姐姐照顾行为
                    configdata.specialActDay = pdata.days;
                    configdata.specialActTackDay = 1;
                    configdata.specialActSaveID = 10001;
                    plotid = configdata.specialActSaveID;
                }
                break;
            case 13:
                if (pmainID <= 4)
                {//妹妹恢复行为
                    configdata.specialActDay = pdata.days;
                    configdata.specialActTackDay = 2;
                    configdata.specialActSaveID = 10002;
                    plotid = configdata.specialActSaveID;
                }
                break;
            case 22:
                if(pdata.plot_recoverBridgeDay>0 || pdata.plot_buildHunterHouseDay > 0)
                {
                    if (timex < 18)
                        plotid = 10003;
                    else
                        plotid = 10013;
                }
                break;
        }
        //结算情况
        if (plotid > 0)
            return Config_t_NpcLife.getOne(plotid);
        else if ((configdata.specialActDay + configdata.specialActTackDay) > pdata.days)
            return Config_t_NpcLife.getOne(configdata.specialActSaveID);
        else
            return null;
    } 
    public bool getSpecialQuestCompleteState(int questid)
    {//

        return true;
    }
}
