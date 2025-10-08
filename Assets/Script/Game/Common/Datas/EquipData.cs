using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EquipData
{
    //项链二个槽，戒指2个槽 护符两个槽
    public ITEM_T2 stype;   //31项链32戒指33护符
    public int equipid;

    public int gem1;
    public int gem2;

    t_Gem gem1data;
    t_Gem gem2data;

    public string describe;
    public t_Gem getGem1data() { return gem1data; }
    public t_Gem getGem2data() { return gem2data; }

    public EquipData(int eqid,ITEM_T2 t2)
    {
        equipid = eqid;
        stype = t2;
    }
    public void setGem(int a1,int a2)
    {
        gem1 = a1;
        gem2 = a2;
        if(a1==0 && a2 == 0)
        {
            describe = ConfigConst.txt_equip_ringNoGemTip;
        }
        else
        {
            describe = "";
            if (a1 != 0)
            {
                gem1data = Config_t_Gem.getOne(Config_t_Item.getOne(a1).connect);
                describe = TranslateConfig.getTranslate(gem1data.sname) + ":" + checkContext(gem1data);
            }
            else
                gem1data = null;
            if (a2 != 0)
            {
                gem2data = Config_t_Gem.getOne(Config_t_Item.getOne(a2).connect);
                describe = describe + (a1 == 0 ? "" : "\n") + TranslateConfig.getTranslate(gem2data.sname) + ":" + checkContext(gem2data);
            }
            else
                gem2data = null;
        }
    }

    string checkContext(t_Gem gem)
    {
        return TranslateConfig.getTranslate(((GEM_TYPE)gem.sprop).ToString()) + gem.param + (gem.stype == 0 ? "%" : "");
    }
}
