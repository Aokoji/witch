using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//通用定时商店
public class Map_ShopNormal : Map_Connect
{
    public SHOPTYPE prefabtype;

    t_ShopNormal data;
    bool isopen;
    string shoptip;
    string opentime;
    string closetime;
    public override void setConnect()
    {
        if (!isopen)
        {
            if (shoptip == "")
            {
                shoptip = TranslateConfig.getTranslate(ConfigConst.tip_shopOpenTime);
                int t1 = Mathf.FloorToInt(data.opentime);
                opentime = (t1 >= 10 ? t1 : "0" + t1) + ":" + (data.opentime - t1 > 0 ? 30 : "00");
                t1 = Mathf.FloorToInt(data.closetime);
                closetime = (t1 >= 10 ? t1 : "0" + t1) + ":" + (data.closetime - t1 > 0 ? 30 : "00");
            }
            PanelManager.Instance.showTips3(string.Format(shoptip, opentime, closetime));
            return;
        };
        base.setConnect();
        var pdata = PlayerManager.Instance.GetPlayerData();
        switch (prefabtype)
        {//在此检查特殊不营业时段
            case SHOPTYPE.农场:
                PanelManager.Instance.OpenPanel(E_UIPrefab.NormalShop_I, new object[] { prefabtype });
                break;
            case SHOPTYPE.果园:
                if (pdata.plot_brokeBarDay > 0 && pdata.plot_brokeBarDay <= pdata.days)
                {
                    if(pdata.mainQuestID>=24 && pdata.mainQuestID <= 27)
                    {
                        PanelManager.Instance.showTips3("当前因故不营业");
                        return;
                    }
                }
                break;
            case SHOPTYPE.酒馆:
                break;
            case SHOPTYPE.面包:
                break;
            case SHOPTYPE.铁匠:
                PlotManager.Instance.startShopChoose_Iron();
                break;
            default:break;
        }
    }
    protected override void refreshSelf()
    {
        if(data==null)
            data = Config_t_ShopNormal.getOne((int)prefabtype);
        isopen = true;
        var tim = BoxManager.Instance.getTimeNow();
        float curtime = tim.x + (tim.y > 0 ? 0.5f : 0);
        if (data.opentime > curtime || data.closetime < curtime)
            isopen = false;
    }
    protected override void setTips(bool isshow)
    {
        if(isopen)
            base.setTips(isshow);
    }
}
public enum SHOPTYPE
{
    none,
    农场,
    果园,
    酒馆,
    面包,
    铁匠,
    剧情商队1,
}