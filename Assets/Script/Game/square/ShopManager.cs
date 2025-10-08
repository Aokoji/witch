using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : CSingel<ShopManager>
{
    Dictionary<SHOPTYPE, shopSaver_Cdata> shopItemDic;  //表商店内容转换
    public void initData()
    {
        shopItemDic = new Dictionary<SHOPTYPE, shopSaver_Cdata>();
        //EventAction.Instance.AddEventGather<int>(eventType.newSeason_I, seasonRefresh);
        loadData();
    }
    void loadData()
    {
        SHOPTYPE t;
        string[] str;
        shopSaver_Cdata ddt;
        foreach (var i in Config_t_ShopNormal._data)
        {
            ddt = new shopSaver_Cdata();
            t = (SHOPTYPE)i.Value.id;
            ddt.opentime = i.Value.opentime;
            ddt.closetime = i.Value.closetime;
            ddt.isseasonSell = i.Value.seasonCheck;
            //常规赋值
            str = i.Value.commonItems.Split('|');
            foreach (var k in str)
                ddt.commonItems.Add(int.Parse(k));
            if (i.Value.seasonCheck)
            {
                string[] sea1 = i.Value.seasonItems.Split('#');
                for(int k = 0; k < 4; k++)
                {
                    str = sea1[k].Split('|');
                    List<int> items1 = new List<int>();
                    foreach (var l in str)
                        items1.Add(int.Parse(l));
                    ddt.seasonItems[k + 1] = items1;
                }
            }
            ddt.islimit = i.Value.islimitopen;
            if (ddt.islimit)
            {
                str = i.Value.specialItem.Split('|');
                var counts = i.Value.specialCount.Split('|');
                for (int k = 0; k < str.Length; k++)
                    ddt.specialLimit[int.Parse(str[k])] = new curstom_Vector2(0, int.Parse(counts[k]));
            }
            shopItemDic[t] = ddt;
        }
        var pdata = PlayerManager.Instance.GetPlayerData().shopLimitSaveList;
        foreach(var i in pdata)
        {//分析玩家限购录入
            SHOPTYPE a = (SHOPTYPE)i.shopid;
            shopItemDic[a].specialLimit[i.buyid].x = i.buycount;
            if (shopItemDic[a].lastTouchDay < i.lastbuyDay)
                shopItemDic[a].lastTouchDay = i.lastbuyDay;//统一商店交互日期
        }
    }

    //正式方法获取商店数据（需要检查更新数据
    public shopSaver_Cdata getShopDataAsEnum(SHOPTYPE s) {
        //检查限购更新
        if (shopItemDic[s].islimit)
        {
            int day = PlayerManager.Instance.GetDays();
            bool upd = false;
            switch (shopItemDic[s].updateType)
            {
                case 0://年更
                    if (shopItemDic[s].lastTouchDay + 90 <= day)
                        upd = true;
                    break;
                case 1://日更
                    if(shopItemDic[s].lastTouchDay != day)
                        upd = true;
                    break;
                case 2://月更
                    if (shopItemDic[s].lastTouchDay + 20 <= day)
                        upd = true;
                    break;
            }
            if (upd)
                foreach (var i in shopItemDic[s].specialLimit)
                    i.Value.x = 0;
        }

        return shopItemDic[s]; 
    }

    //购买操作（记录用
    public void buyActive()
    {

    }
    public void saveShopData()
    {
        List<ShopLimitSaveData> list = new List<ShopLimitSaveData>();
        foreach(var i in shopItemDic)
        {//存储常规数据中的玩家限购数据
            if (i.Value.islimit)
            {
                foreach( var k in i.Value.specialLimit)
                {
                    if (k.Value.x > 0)
                    {
                        ShopLimitSaveData a = new ShopLimitSaveData();
                        a.shopid = (int)i.Value.stype;
                        a.buyid = k.Key;
                        a.buycount = k.Value.x;
                        a.lastbuyDay = i.Value.lastTouchDay;
                        list.Add(a);
                    }
                }
            }
        }
        PlayerManager.Instance.GetPlayerData().shopLimitSaveList = list;
    }
}

public class shopSaver_Cdata
{//读取用，存储商店所有信息
    public SHOPTYPE stype;

    public float opentime;
    public float closetime;
    public int updateType;  //更新类型0默认90天，1单次当天商店，2周期商店月
    public List<int> commonItems;
    public bool isseasonSell;   //是否读取季节性数据
    public Dictionary<int, List<int>> seasonItems;
    public bool islimit;    //是否限购（特殊道具）
    //public List<Vector2Int> specialLimit;  //限购 表数据参考
    public Dictionary<int, curstom_Vector2> specialLimit;    //物品id，当前消耗数量，额定最大数量
    public int lastTouchDay;    //最后交互日期

    public shopSaver_Cdata()
    {
        commonItems = new List<int>();
        seasonItems = new Dictionary<int, List<int>>();
        specialLimit = new Dictionary<int, curstom_Vector2>();
    }
}

