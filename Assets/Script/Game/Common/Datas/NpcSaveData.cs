using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class NpcSaveData : BaseData
{
    public int npcid;
    public int openuint;    //>=主线id开放角色

    public int favor;   //好感值

    public List<int> aboutQuest;    //无发布者匹配则为交谈任务,记录guid
    public int needQuest;   //个人任务0没有

    //好感任务相关
    public bool star4quest;
    public bool star6quest;
    public bool star8quest;

    public bool isplay4Plot;
    public bool isplay6Plot;
    public bool isplay8Plot;

    //特殊行为参数
    public int specialActDay;  //特殊行为发生天数（触发
    public int specialActTackDay;   //特殊行为留滞天数  包括今天
    public int specialActSaveID;    //特殊行为发生 任务对应
    
    public NpcSaveData(int id,int openUnit)
    {
        npcid = id;
        openuint = openUnit;
        aboutQuest = new List<int>();
        needQuest = 10;
    }
}
