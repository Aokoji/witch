using customEvent;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class NpcManager : CSingel<NpcManager>
{
    Dictionary<int, NpcNormalData> npcDataDic;      //npc数据字典
    Dictionary<int, NPC_Controller> npcEntityDic;       //npc实体字典
    public bool isinitsuccess=false;

    public void initData()
    {
        npcDataDic = new Dictionary<int, NpcNormalData>();
        npcEntityDic = new Dictionary<int, NPC_Controller>();
        //初始化所有npc的行为事件
        var config = GameManager.Instance.getconfig().npcList;
        foreach(var i in config)
        {
            npcDataDic[i.npcid] = new NpcNormalData(i);
        }
        int nid = 0;
        List<t_NpcLife> nlist = new List<t_NpcLife>();
        foreach(var i in Config_t_NpcLife._data)
        {
            if (nid == 0)
                nid = i.Value.actid;
            if (nid != i.Value.actid)
            {
                npcDataDic[nlist[0].npcid].addLife(nlist);
                nlist = new List<t_NpcLife>();
                nid = i.Value.actid;
            }
            nlist.Add(i.Value);
        }
        npcDataDic[nlist[0].npcid].addLife(nlist);
        EventAction.Instance.AddEventGather<int, int>(eventType.changeMap_II, changeMapCheck);
        EventAction.Instance.AddEventGather<int, int>(eventType.timeChanged_II, ontimechanged);
        EventAction.Instance.AddEventGather(eventType.plotTalk, npctimeStop);
        EventAction.Instance.AddEventGather(eventType.plotStartNormal, npctimeStop);
        EventAction.Instance.AddEventGather(eventType.plotStartClear, onplotWithClear);
        EventAction.Instance.AddEventGather(eventType.plotComplete, onplotComplete);
        isinitsuccess = true;
    }
    public void talkwithNpc(int id)
    {
        npcEntityDic[id].talkWithPlayer();
    }

    //接取关于npc的任务，加入关联
    public void getQuestAboutNpc(QuestData q)
    {
        if(q._data.questType == (int)QUEST_TYPE.交谈)
        {
            foreach (var i in q.needID)
                npcDataDic[i].getConfig().aboutQuest.Add(q.guid);
            return;
        }
        if (q._data.questType == (int)QUEST_TYPE.主动提交)
        {
            if (q.npcid != q.needID[0])
                npcDataDic[q.needID[0]].getConfig().aboutQuest.Add(q.guid);
        }
        if (q.npcid == 0) return;   //0代表特殊任务，无发布人，自动检测完成
        npcDataDic[q.npcid].getConfig().aboutQuest.Add(q.guid);
    }
    //放弃或完成npc的任务，加入关联
    public void releaseQuestAboutNpc(QuestData q)
    {
        if (q._data.questType == (int)QUEST_TYPE.交谈)
        {//移除可能的关联
            foreach (var i in q.needID)
                npcDataDic[i].getConfig().aboutQuest.Remove(q.guid);
        }
        if (q._data.questType == (int)QUEST_TYPE.主动提交)
            npcDataDic[q.needID[0]].getConfig().aboutQuest.Remove(q.guid);
        if (q.npcid == 0) return;
        npcDataDic[q.npcid].getConfig().aboutQuest.Remove(q.guid);
    }
    //检查个人任务并接受（删除数据
    public void checkSelfQuestAndConfirm(int questid,int npcid)
    {
        int aa = npcDataDic[npcid].getConfig().needQuest;
        if (aa > 0 && questid == aa)
            npcDataDic[npcid].takenSelfQuest();
    }
    public bool checkQuestSpecialCompleteNpc(int npcid,int quest)
    {//和npc相关特殊任务是否完成检测
        return npcDataDic[npcid].getSpecialQuestCompleteState(quest);
    }
    /// <summary>
    /// 获取npc的全部关联数据
    /// </summary>
    public NpcNormalData getNpcNormalData(int npcid) { return npcDataDic[npcid]; }

    //切换地图监听
    void changeMapCheck(int mapid,int direct)
    {
        //获取当前时间
        Vector3Int curtime = BoxManager.Instance.getTimesys().getTimeWithSecond();
        float timefloat = exchangeTimeNum(curtime.x, curtime.y);
        int mainquestid = PlayerManager.Instance.GetPlayerData().mainQuestID;
        if (mapid == ConfigConst.cityMapID)
        {//城市活动
            var date= BoxManager.Instance.getTimesys().getDate();
            //刷新地图上的npc
            //检索所有npc
            foreach (var i in npcDataDic)
            {
                if (i.Value.getConfig().openuint >= mainquestid) continue;
                //分析时间行为
                t_NpcLife act = i.Value.getDateLife(date.x, date.y, timefloat);
                //开始判断行为
                //2给与时间，自行推演
                createNpc(i.Key);
                npcEntityDic[i.Key].halfAction(act,timefloat,curtime.y, curtime.z);

            }
        }
        else if (MapManager.Instance.getCurMap().getMapType()==MAP_TYPE.屋子)
        {
            var date = BoxManager.Instance.getTimesys().getDate();
            //在限定的屋子内  进行npc刷新
            foreach (var i in npcDataDic)
            {//遍历每个作息表
                if (i.Value.getConfig().openuint >= mainquestid) continue;
                //分析时间行为
                t_NpcLife act = i.Value.getDateLife(date.x, date.y, timefloat);
                //看你在不在屋子
                if (act.houseID != mapid)   //不是这张图
                {
                    if (npcEntityDic.ContainsKey(act.npcid))
                        npcEntityDic[i.Key].houseSleep();
                }
                else
                {//在屋里
                    createNpc(i.Key);
                    npcEntityDic[i.Key].setHouse(act);
                }
                    
            }
        }
        else
        {//回收   不在城镇相关
            if(npcEntityDic.Count>0)
                foreach(var i in npcEntityDic)
                {
                    i.Value.houseSleep();
                }
        }
    }
    //只有在屋外会触发
    void ontimechanged(int hour,int clock)
    {
        if (MapManager.Instance.getCurMap().mapid == ConfigConst.cityMapID)
        {
            var date = BoxManager.Instance.getTimesys().getDate();
            float ftime = hour;
            if (clock > 0) ftime += 0.5f;
            foreach (var i in npcDataDic)
            {
                //分析时间行为
                t_NpcLife act = i.Value.getTimeChangedLife(date.x, date.y, ftime);
                if (act == null) return;    //无行为，继续当前
                //判断是否在屋外开始
                if((act.actType!=0 && act.actType!=3 && act.houseID > 0)||(act.houseID==0))
                {
                    createNpc(i.Key);
                    npcEntityDic[i.Key].doAction(act);
                }
                else
                {
                    //其他情况则是 houseid>0 且为idle和徘徊状态 代表在屋内
                    createNpc(i.Key);
                    npcEntityDic[i.Key].houseSleep();
                }
            }
        }
    }
    void createNpc(int npcid)
    {
        if (!npcEntityDic.ContainsKey(npcid))
        {
            var obj = AssetManager.loadAsset<GameObject>("ui/actor/" + Config_t_Npc.getOne(npcid).modelpath);
            var t = UnityEngine.Object.Instantiate(obj);
            t.transform.SetParent(BoxManager.Instance.getActorRank());
            t.transform.localScale = Vector3.one;
            var npcdata = t.GetComponent<NPC_Controller>();
            npcdata.initData(npcid);
            t.GetComponent<NodeTalkingActor>()?.initData(npcid);
            npcEntityDic[npcid] = npcdata;
        }
        else
            npcEntityDic[npcid].resetState();
    }
    //获取是否在家
    public bool getNpcAtHome(int homeid)
    {
        foreach(var i in npcEntityDic)
        {
            if (i.Value.getcurStateAction().houseID == homeid && i.Value.curComplete)
                return true;
        }
        return false;
    }

    //quest调用 获取任务发布人
    public int getRandomNpcID() { return Random.Range(1, npcDataDic.Count); }
    //查询npcid
    public t_Npc getNpc(int id) { return npcDataDic[id]._data; }

    //剧情监听
    void npctimeStop()
    {
        foreach (var i in npcEntityDic)
            if (i.Value.gameObject.activeSelf)
                i.Value.setStopCur();
    }
    void onplotWithClear()
    {
        foreach (var i in npcEntityDic)
        {
            if (i.Value.gameObject.activeSelf)
            {
                i.Value.setStopHide();
                //i.Value.houseSleep(null);
            }
        }
    }
    void onplotComplete()
    {
        foreach (var i in npcEntityDic)
            i.Value.setactive();
    }

    //---------------------------   小工具

    //得到带小数点的时间类型（转换工具
    float exchangeTimeNum(int hour,int clock)
    {
        float ftime = hour;
        if (clock > 0) ftime += 0.5f;
        return ftime;
    }
    public void saveNpcData()
    {
        List<NpcSaveData> a = new List<NpcSaveData>();
        foreach (var i in npcDataDic)
        {
            i.Value.setNewDay();
            a.Add(i.Value.getConfig());
        }

        GameManager.Instance.getconfig().npcList = a;
    }
}
