using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;
using System;
using System.Xml.Linq;

public class BagManager:CSingel<BagManager>
{
    public Dictionary<int, Dictionary<int, BagData>> baglist;   //背包布局
    public Dictionary<int,BagData> bagitem;     //背包内容

    public int cursit;  //当前index

    public void initData()
    {
        baglist = new Dictionary<int, Dictionary<int, BagData>>();
        bagitem = new Dictionary<int, BagData>();
        EventAction.Instance.AddEventGather<int>(eventType.onChangeBottomBar, changesit);
        cursit = 0;
    }
    public BagData getCurBagPos(int r,int c)
    {
        if (baglist.ContainsKey(r) && baglist[r].ContainsKey(c))
            return baglist[r][c];
        else
            return null;
    }
    //重新从player赋值
    public void resetDic()
    {
        var dat = PlayerManager.Instance.GetPlayerData();
        for (int i = 0; i < 1 + dat.baglevel; i++)
            baglist[i] = new Dictionary<int, BagData>();
        if(dat.takenItem.Count>0)
            foreach (var i in dat.takenItem)
            {
                bagitem.Add(i.id, i);
                baglist[i.row][i.colum] = i;
            }
    }
    //背包交换
    public void changeTwo(BagData dd,int torow,int tocol)
    {
        BagData rsave;
        if (baglist[torow].ContainsKey(tocol))
        {
            rsave = baglist[torow][tocol];
            rsave.row = dd.row;
            rsave.colum = dd.colum;
            baglist[torow][tocol] = baglist[dd.row][dd.colum];
            baglist[dd.row][dd.colum] = rsave;
            baglist[torow][tocol].row = torow;
            baglist[torow][tocol].colum = tocol;
        }
        else
        {
            baglist[torow][tocol] = baglist[dd.row][dd.colum];
            baglist[dd.row].Remove(dd.colum);
            baglist[torow][tocol].row = torow;
            baglist[torow][tocol].colum = tocol;
        }
    }
    //置换物品（装备）脱下
    public BagData changeOutForce(int row, int col, BagData equip)
    {
        BagData rsave = null;
        if (baglist[row].ContainsKey(col))
        {
            rsave = baglist[row][col];
            baglist[row][col] = equip;
            equip.row = row;
            equip.colum = col;
        }
        else
        {
            baglist[row][col] = equip;
            equip.row = row;
            equip.colum = col;
        }
        if (rsave != null)
        {
            bagitem.Remove(rsave.id);
        }
        bagitem.Add(equip.id, equip);
        return rsave;
    }

    //获取到背包（顺序      id,数量，是否header提示，是否广播强获取（获取动画
    public bool getItemBag(int id,int num,bool isshowtip=false,bool iscast=false)
    {
        BagData dat;
        if (bagitem.ContainsKey(id))
        {
            dat = bagitem[id];
            dat.num += num;
            if (isshowtip)
                PanelManager.Instance.getheader().addItemGetWillTip(id, num);
        }
        else
        {
            dat = new BagData();
            dat.id = id;
            dat.num = num;
            var dd = Config_t_Item.getOne(id);
            dat.itemType1 = dd.type1;
            dat.itemType2 = dd.type2;
            dat.sname = dd.sname;
            dat.icon = dd.iconname;
            dat.describe = dd.describe;
            if (dat.itemType1 == (int)ITEM_TYPE.首饰)
                dat.equip = new EquipData(dat.id, (ITEM_T2)dd.type2);
            bool check = false;
            //检查背包空不空
            foreach(var i in baglist)
            {
                for(int k = 0; k < ConfigConst.bagconstRow; k++)
                {
                    if (!i.Value.ContainsKey(k))
                    {
                        dat.row = i.Key;
                        dat.colum = k;
                        dat.saveid = 0;
                        i.Value[k] = dat;
                        check = true;
                        break;
                    }
                }
                if (check) break;
            }
            if (!check)
            {
                //包满了
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_BagFull));
                return false;
            }
            bagitem.Add(id, dat);
            if (dat.row == 0) EventAction.Instance.TriggerAction(eventType.resetHeaderBottom);
            if (isshowtip)
                PanelManager.Instance.getheader().addItemGetWillTip(id, num);
        }
        EventAction.Instance.TriggerAction(eventType.all_GetSthAction_IIB, id, num, iscast);
        return true;
    }
    //获得装备到背包
    public void getEquipBag(int id,int gem1,int gem2,bool isshowtip=false)
    {
        if (!getbagFull())
        {
            int eqid = GameManager.Instance.getconfig().bagGid;
            var dat = new BagData();
            dat.id = eqid;
            eqid++;
            GameManager.Instance.getconfig().bagGid = eqid;
            dat.num = 1;
            var dd = Config_t_Item.getOne(id);
            dat.itemType1 = dd.type1;
            dat.itemType2 = dd.type2;
            dat.sname = dd.sname;
            dat.icon = dd.iconname;
            dat.describe = dd.describe;
            dat.equip = new EquipData(id, (ITEM_T2)dd.type2);
            dat.equip.setGem(gem1, gem2);
            bool isfound=false;
            foreach (var i in baglist)
            {
                for (int k = 0; k < ConfigConst.bagconstRow; k++)
                {
                    if (!i.Value.ContainsKey(k))
                    {
                        dat.row = i.Key;
                        dat.colum = k;
                        dat.saveid = 0;
                        i.Value[k] = dat;
                        isfound = true;
                        break;
                    }
                }
                if (isfound) break;
            }
            bagitem.Add(dat.id, dat);
            if (dat.row == 0) EventAction.Instance.TriggerAction(eventType.resetHeaderBottom);
            if (isshowtip)
                PanelManager.Instance.getheader().addItemGetWillTip(id, 1);
        }
    }
    //获取硬币
    public int getBagCoin()
    {
        if (bagitem.ContainsKey(ConfigConst.commonCoinID))
            return bagitem[ConfigConst.commonCoinID].num;
        else
            return 0;
    }
    public bool payCoin(int num)
    {
        return deleteOneItem(ConfigConst.commonCoinID, num);
    }
    //获取背包能否添加该id物品
    public bool getBagAddItemFull(int itemid) { return bagitem.ContainsKey(itemid); }
    //获取背包是否塞满(true为满了
    public bool getbagFull() { return bagitem.Count >= PlayerManager.Instance.GetPlayerData().baglevel * 9 + 9; }
    //获取剩余空间
    public int getbagResidue() { return PlayerManager.Instance.GetPlayerData().baglevel * 9 + 9 - bagitem.Count; }
    //寻找目标id的bagdata
    public BagData getBagItemByID(int id)
    {
        if (bagitem.ContainsKey(id))
            return bagitem[id];
        else
            return null;
    }
    public void deleteOneSquare(int r,int c)
    {
        if (baglist[r].ContainsKey(c))
        {
            var node = baglist[r][c];
            bagitem.Remove(node.id);
            baglist[r].Remove(c);
        }
        else
        {
            PanelManager.Instance.showTips3("移动失败");
        }
    }
    public bool deleteOneItem(int itemid,int num=1,bool istip=false)
    {
        if (bagitem.ContainsKey(itemid))
        {
            var bgdata = bagitem[itemid];
            if (bgdata.num < num) return false;
            if (istip)
                PanelManager.Instance.getheader().addItemGetWillTip(itemid, -num);
            if (bgdata.num-num <= 0)
            {
                baglist[bgdata.row].Remove(bgdata.colum);
                bagitem.Remove(itemid);
            }
            else
                bgdata.num -= num;
            if (bgdata.row == 0) EventAction.Instance.TriggerAction(eventType.resetHeaderBottom);
            return true;
        }
        return false;
    }

    void changesit(int num)
    {
        cursit = num;
    }
    public BagData getCurSittingItem()
    {
        if (baglist.ContainsKey(0) && baglist[0].ContainsKey(cursit))
            return baglist[0][cursit];
        else
            return null;
    }
}
