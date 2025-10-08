using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AAAData
{//游戏存档数据
    public int guid;        //10001起，当前可用
    public List<AsaveData> saveList;
    public void initData()
    {
        saveList = new List<AsaveData>();
        saveList.Add(new AsaveData());
        saveList.Add(new AsaveData());
        saveList.Add(new AsaveData());
    }
}

[Serializable]
public class AsaveData
{
    public int id;  //存档id
    public string sname;    //人物名
    public string dateseason;   //月日周
    public string dateday;
    public string dateweek;
    public string savertime;    //存储时间
}

