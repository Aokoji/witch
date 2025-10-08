using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class coreplay_potCreate_peifangMessage : UIBase
{
    public ui_itemNodeSmall showicon;
    public Text sname;
    public Text havenum;

    string transhave;
    public void setData(int id) //æÌ÷·id
    {
        var dat = Config_t_Potion.getOne(id);
        showicon.initData(id);
        sname.text = dat.sname;
        var bb = BagManager.Instance.getBagItemByID(id);
        if (transhave != "")
            transhave = TranslateConfig.getTranslate(ConfigConst.txt_shopHavingItemNum);
        havenum.text = string.Format(transhave, bb!=null ? bb.num : "0");
    }
}
