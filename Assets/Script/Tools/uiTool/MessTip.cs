using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MessTip : TipsBase
{
    public Text sname;
    public Text typename;

    public override void messTip(Vector3 pos, t_Item data)
    {
        base.messTip(pos, data);
        transform.position = pos;
        sname.text = TranslateConfig.getTranslate(data.sname);
        if (data.type2 != 0)
            typename.text = TranslateConfig.getTranslate("类型：") + TranslateConfig.getTranslate(((ITEM_T2)data.type2).ToString());
        else
            typename.text = TranslateConfig.getTranslate("类型：") + TranslateConfig.getTranslate(((ITEM_TYPE)data.type1).ToString());
        context.text = TranslateConfig.getTranslate(data.describe);
        allowClick = false;
    }

    public override void messTipEquip(Vector3 pos, EquipData eqp)
    {
        base.messTipEquip(pos, eqp);
        transform.position = pos;
        sname.text = TranslateConfig.getTranslate(eqp.stype.ToString());
        typename.text = TranslateConfig.getTranslate("类型：") + TranslateConfig.getTranslate(ITEM_TYPE.首饰.ToString());
        context.text = eqp.describe;
        allowClick = false;
    }
}
