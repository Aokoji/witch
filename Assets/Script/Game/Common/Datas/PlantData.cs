using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlantData
{
    public int row;
    public int col;
    public int plantType;

    public int takeID;  //持有主物体id，根据planttype判断取值

    //植株
    public int seedid;          //种子id
    public int rankseed;    //种子阶段 0123
    public int plantDays;   //哪天种的
    public bool raind;
    public int growDay;   //成长天数

    public bool iscompleted;    //成熟过（针对重复收获

    public int muxiDay; //虫害天数（第几天
    public int muxiLevel;   //0默认   1严重

}
public enum E_PLANTTYPE
{
    normal=0,
    plant=1,
    hole=2,
    rehole=3,
    wiltplant=4,    //枯萎植物
}
