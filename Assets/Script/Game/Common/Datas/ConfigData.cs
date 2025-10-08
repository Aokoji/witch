using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ConfigData
{

    public int questGid;    //现用，每次用过后存下没用过的
    public List<QuestData> questAliveList;
    //public int questNeedCheckTrust;   //暂存需要监听声望的任务
    public int lastQuestDay;    //系统创建任务参考值
    public List<NpcSaveData> npcList;
    public int bagGid;  //装备使用的特殊gid从10w开始

    public List<MapSaveData> mapsave;       //地图创建组件
    public List<MapMushData> mushsave;      //蘑菇箱

    public void initData()
    {
        questAliveList = new List<QuestData>();
        npcList = new List<NpcSaveData>();
        mapsave = new List<MapSaveData>();
        mushsave = new List<MapMushData>();
        bagGid = 100000; //应该不会超过10w个物品 （直接用
        foreach (var i in Config_t_Npc._data)
        {
            if (i.Value.isuse)
                npcList.Add(new NpcSaveData(i.Value.id,i.Value.openNumQuest));
        }
        for(int i = 0; i < 6; i++)
        {
            mushsave.Add(new MapMushData());
        }
    }

    public int questgidPlus()
    {
        int result = questGid;
        questGid++;
        return result;
    }
}
