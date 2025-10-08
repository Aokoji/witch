using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

//玩家的蘑菇箱管理
public class S_MapQuest_MushBoxPlayer : S_MapQuestActivationBase
{
    public MushBoxInYard[] mushboxs;

    Dictionary<int, Dictionary<int, MushBoxInYard>> mushdic;
    //初始化，不用直接判定，第一遍会刷新
    protected override void initDataRewrite()
    {
        gameObject.SetActive(false);
        //初始化表
        mushdic = new Dictionary<int, Dictionary<int, MushBoxInYard>>();
        var aa = GameManager.Instance.getconfig().mushsave;
        for (int i = 0; i < aa.Count; i++)
        {
            var p = mushboxs[i].posFront;
            if (!mushdic.ContainsKey(p.x))
                mushdic[p.x] = new Dictionary<int, MushBoxInYard>();
            mushdic[p.x][p.y] = mushboxs[i];
            mushboxs[i].initData(aa[i]);
        }
    }

    public override void checkMapOpenRefresh()
    {
        if (PlayerManager.Instance.GetPlayerData().isOpenMushBox || GameManager.istest)
        {//刷新载入每个箱子
            foreach (var i in mushboxs)
                i.checkGrowState();
            gameObject.SetActive(true);
        }
        else
            gameObject.SetActive(false);
    }

    public override bool checkCanUseItem(int row, int col, t_Item item, int specialTag = 0)
    {//水，干燥剂，营养剂        是不检查的
        if (item.type1 == (int)ITEM_TYPE.菌菇孢子)
            if (mushdic.ContainsKey(row) && mushdic[row].ContainsKey(col) && mushdic[row][col].checkItemCanUse(item))
                return true;
        if (item.type2 == (int)ITEM_T2.蘑菇营养剂)
            return true;
        if(item.type2 == (int)ITEM_T2.蘑菇干燥粉)
            return true;
        if (item.type2 == (int)ITEM_T2.water)
            return true;
        if (item.type2 == (int)ITEM_T2.shovel)
            if (mushdic.ContainsKey(row) && mushdic[row].ContainsKey(col) && mushdic[row][col].checkItemCanUse(item))
                return true;
        return false;
    }
    public override void useSthItem(int row, int col, t_Item item)
    {
        if (item.type1 == (int)ITEM_TYPE.菌菇孢子 || item.type2 == (int)ITEM_T2.蘑菇营养剂 || item.type2 == (int)ITEM_T2.蘑菇干燥粉 || item.type2 == (int)ITEM_T2.water || item.type2 == (int)ITEM_T2.shovel)
        {
            if (mushdic.ContainsKey(row) && mushdic[row].ContainsKey(col))
                mushdic[row][col].useSth(item);
        }
    }
    public override void touchNode(int row, int col)
    {
        if (mushdic.ContainsKey(row) && mushdic[row].ContainsKey(col))
            mushdic[row][col].touchItem();
    }
}
