using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MapMushData : BaseData
{//地图上的蘑菇箱数据
    public int mushid;      //当前种子
    public string sname;
    public int plantDay;    //播种日,不太需要
    public int growDay;
    public int wetNum;  //湿度
    public int nutNum;  //营养

    public int wetneed;
    public int wetneed2;
    public int nutcost;
    public int wetcost;
    public int growNeedDay;
    public int finItemID;

    public int finScore;    //评分
    public void afterDay()
    {
        //评级
    }
    public void setSeed(int id)
    {
        mushid = id;
        growDay = 0;
        var a = Config_t_Plant.getOne(id);
        sname = a.sname;
        wetneed = a.wetNeed;
        wetneed2 = a.wetNeed2;
        nutcost = a.nutCost;
        wetcost = a.wetCost;
        growNeedDay = a.growtime1;
        finItemID = a.finalItem;
        finScore = 100;
    }
    public void reset()
    {
        mushid = 0;
    }
}
