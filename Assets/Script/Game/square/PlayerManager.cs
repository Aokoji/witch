using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class PlayerManager : CSingel<PlayerManager>
{
    PlayerData playerdata; //元数据
    public PlayerData GetPlayerData() { return playerdata; }
    //  ------------    解析数据
    public bool loadsuccess= false;
    PlayerController player;
    public PlayerController getPlayerEntity() { return player; }

    public void init(PlayerData dat)
    {
        playerdata = dat;
        loadTestCardData();
        loadsuccess = true;
        EventAction.Instance.AddEventGather<int, int>(eventType.changeMap_II, loadMapPlayer);
    }

    void loadMapPlayer(int mapid,int direct)
    {
        loadPlayerToActor(MapManager.Instance.getCurMap().getPosAsIndex(direct));
    }
    //把player挂载到场景
    public void loadPlayerToActor(Vector3 worldPos)
    {
        if (player == null)
        {
            var obj = AssetManager.loadAsset<GameObject>("ui/actor/playerT2");
            var t = UnityEngine.Object.Instantiate(obj);
            t.transform.SetParent(BoxManager.Instance.getActorRank());
            t.transform.localScale = Vector3.one;
            //t.transform.localPosition = Vector3.zero;
            player = t.GetComponent<PlayerController>();
            player.initData();
            BoxManager.Instance.mainCamera.initCameraA(t.transform);
        }
        else
        {
            player.gameObject.SetActive(true);
        }
        player.transform.position = worldPos;
    }

    //private string CARD_TEST_PATH = "config/assetdata/playersave";
    public void loadTestCardData()
    {
        //重构字典
        //背包重构
        BagManager.Instance.resetDic();
        //仓库

    }

    //--------------------------------数据互动操作
    #region 获取数据
    public int GetDays() { return playerdata.days; }    //获取第几天
    public Vector3 getPlayPos() { return player.colliderPos.position; }     //获取预制体位置
    public List<QuestData> getplayerQuestList() { return playerdata.questList; }    //获取任务列表（当前
    public int getMainIndex() { return playerdata.mainQuestID; }    //获取主线进度
    #endregion

    public void getTrust(int num)
    {
        int aa = playerdata.trustNum + num;
        int n = getTrustLevelMax(playerdata.workShopLevel);
        if (aa > n)
            playerdata.trustNum = n;
        else
            playerdata.trustNum = aa;
        EventAction.Instance.TriggerAction(eventType.all_GetTrustNumFinal, playerdata.trustNum);

    }
    public int getTrustLevelMax(int level)
    {
        switch (level)
        {
            case 0:return 200;
            case 1:return 450;
            case 2:return 800;
            case 3:return 1400;
            default:return 0;
        }
    }
    public bool getTrustFull()
    {
        if (getTrustLevelMax(playerdata.workShopLevel) == playerdata.trustNum)
            return true;
        return false;
    }
    //直接学习到卷轴的魔法，省略获得步骤，但需要提示学习弹窗
    public bool learnedMagicScroll(int id)
    {
        if (playerdata.learndMagic.Contains(id))
            return false;
        playerdata.learndMagic.Add(id);
        playerdata.learningMagic.Add(new curstom_Vector2(id, 0));
        return true;
    }
    //返回是否学习完成（要显示获得）
    public bool learnedDeskMagic(int id,int percent)
    {//根据百分比判断加多少
        int hardgap = Config_t_Magic.getOne(id).learnHard;
        if (hardgap != 0)
            hardgap = percent * 10 / (6 - hardgap);
        else
            hardgap = percent;
        foreach(var i in playerdata.learningMagic)
        {
            if (i.x == id)
            {
                playerdata.learningMagic.Remove(i);
                playerdata.learndMagic.Add(id);
                EventAction.Instance.TriggerAction(eventType.all_LearnedMagic_I, id);
                return true;
            }
        }
        return false;
    }
    //获取配方
    public bool learnedPeifang_med(t_Item ids)
    {//获得药剂配方
        int id = ids.connect;
        if (playerdata.peifang_med.Contains(id))
            return false;
        else
        {
            playerdata.peifang_med.Add(id);
            //移除物品
            BagManager.Instance.deleteOneItem(id);
            //+++预留大获得提示方框（用于闲时显示)
            //header提示  或者强制提示
            return true;
        }
    }
    public void learnedPeifang_cook()
    {

    }
    //接取任务
    public void takenQuest(QuestData quest, bool isred = false,bool ismain=false)
    {
        quest.isRed = isred;
        quest.takeDate = playerdata.days;
        if (ismain)
        {
            playerdata.redMainTip = true;
            playerdata.ismainComplete = false;
        }
        playerdata.questList.Add(quest);
        //计算相关npc数据
        NpcManager.Instance.getQuestAboutNpc(quest);
    }
    //检查当前主线是否完成
    public bool checkMainQuestComplete()
    {
        int foundid = Config_t_QuestMain.getOne(playerdata.mainQuestID).tableID;
        foreach (var i in playerdata.questList)
            if (i._data.id == foundid)
                return false;
        return true;
    }
    //释放任务，在任务manager处理过奖励了
    public void questSubmit(QuestData q)
    {
        playerdata.questList.Remove(q);
        NpcManager.Instance.releaseQuestAboutNpc(q);
    }
    public void giveUpQuest(int guid)
    {
        var data = playerdata.questList;
        for (int i = 0; i < data.Count; i++)
        {
            if (data[i].guid == guid)
            {
                data.RemoveAt(i);
                NpcManager.Instance.releaseQuestAboutNpc(data[i]);
                return;
            }
        }
        Debug.LogError("noquestID  !!!!  " + guid);
    }

    //特殊任务的特殊完成度修改
    public void specialSetQuestCompNum(int guid,int index,int addnum)
    {
        if (index > 3)
        {
            Debug.LogError("特殊修改下标越界");
            return;
        }
        foreach(var i in playerdata.questList)
        {
            if (i.guid == guid)
            {
                i.compCounts[index] += addnum;
                if (i.compCounts[index] > i.needNum[index])
                    i.compCounts[index] = i.needNum[index];
            }
        }
    }
    //获取和player相关的数值  用于特殊任务显示
    public int getPlayerItemSpecialByID(int id)
    {
        t_Item t = Config_t_Item.getOne(id);
        if (t.type1 == (int)ITEM_TYPE.声望)
            return playerdata.trustNum;

        //什么特殊的都没有则返回物品
        var bdata = BagManager.Instance.getBagItemByID(id);
        return bdata == null ? 0 : bdata.num;
    }

    public void takeEquip(BagData eq,ITEM_T2 tp)
    {
        switch (tp)
        {
            case ITEM_T2.宝石项链:playerdata.equipNeck = eq; break;
            case ITEM_T2.黄铜戒指:playerdata.equipRing = eq; break;
            case ITEM_T2.护身符:playerdata.equipAmulet = eq; break;
            default:break;
        }
    }
    public void setInlayEquip(BagData eqp,int day)
    {
        //宝石升级
        playerdata.ironSaveGem = eqp;
        playerdata.ironSaveBackDay = day;
    }

    //检查是否满
    public bool checkhp() { return playerdata.hpcur == playerdata.hpmax; }
    public bool checkHpEnough(int spend) { return playerdata.hpcur >= spend; }
    public void addhp(int num)
    {
        playerdata.hpcur += num;
        if (playerdata.hpcur >= playerdata.hpmax)
            playerdata.hpcur = playerdata.hpmax;
        if (playerdata.hpcur <= 0)
        {
            playerdata.hpcur = 0;
            EventAction.Instance.TriggerAction(eventType.playerDead);
        }
        PanelManager.Instance.getheader().refreshHp(num);
    }
    public bool checkmp(int willspend) { return playerdata.mpcur >=willspend; }
    public void addmp(int num)
    {
        playerdata.mpcur += num;
        if (playerdata.mpcur >= playerdata.mpmax)
            playerdata.mpcur = playerdata.mpmax;
        PanelManager.Instance.getheader().refreshMp(num);
    }

    public bool moneyuse(int num)
    {
        if(num<0 && playerdata.money + num <= 0)
        {
            //钱不够
            return false;
        }
        PanelManager.Instance.getheader().addMoney(num);
        playerdata.money += num;
        return true;
    }

    public void sleepBed()
    {
        playerdata.hpcur = playerdata.hpmax;
        playerdata.mpcur += playerdata.mpmax * ConfigConst.day_recover_mp / 100;
        if (playerdata.mpcur >= playerdata.mpmax)
            playerdata.mpcur = playerdata.mpmax;
        //savePlayerData();
    }

    public void savePlayerData()
    {
        playerdata.days++;
        playerdata.day++;
        if(playerdata.day>30)
        {
            playerdata.day = 1;
            playerdata.month++;
            if (playerdata.month > 4)
                playerdata.month = 1;
            EventAction.Instance.TriggerAction(eventType.newSeason_I, playerdata.month);
        }
        playerdata.week++;
        if (playerdata.week > 7) playerdata.week = 1;
        MapManager.Instance.syncDicData();

        playerdata.takenItem.Clear();
        foreach (var i in BagManager.Instance.bagitem)
            playerdata.takenItem.Add(i.Value);
        //AssetManager.saveJson(Main.S_SaverNames.pdata.ToString(), playerdata);
    }
}
