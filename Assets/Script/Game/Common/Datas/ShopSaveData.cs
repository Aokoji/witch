using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ShopLimitSaveData//作为单条限购数据
{//商店数据限制相关
    public int shopid;  //对应表商店id 
    public int buyid;
    public int buycount;//特殊物品消费数
    public int lastbuyDay;  //记录最后购买交互天数，计算是否刷新
}
//数据读取后拆解融入manager中的数据字典