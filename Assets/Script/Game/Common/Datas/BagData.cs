using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BagData : BaseData
{
    public int id;
    public int num;

    public int itemType1;
    public int itemType2;
    public string sname;
    public string icon;
    public string describe;

    public int saveid;  //存在哪 0背包1仓库
    public int row;
    public int colum;

    //卷轴
    public int studyProgress;   // 研究进度     百分比     普通研究gem+20，对子+10 系数为该值减去结果，最大为0-8

    //装备
    public EquipData equip;

    public BagData copy()
    {
        BagData result = new BagData();
        result.id = id;
        result.num = num;
        result.itemType1 = itemType1;
        result.sname = sname;
        result.icon = icon;
        result.describe = describe;
        result.saveid = saveid;
        result.row = row;
        result.colum = colum;
        result.studyProgress = studyProgress;
        result.equip = equip;

        return result;
    }
}
