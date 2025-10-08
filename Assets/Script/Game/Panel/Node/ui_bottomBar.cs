using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//主ui快捷物品栏
public class ui_bottomBar : UIBase
{
    public ui_itemNode[] list;
    public void initList()
    {
        BagData b;
        for (int i = 0; i < list.Length; i++)
        {
            b = BagManager.Instance.getCurBagPos(0, i);
            list[i].setData(b, i);
        }
    }
    public void resetList()
    {
        BagData b;
        for(int i = 0; i < list.Length; i++)
        {
            b = BagManager.Instance.getCurBagPos(0, i);
            list[i].refresh(b);
        }
    }
}
