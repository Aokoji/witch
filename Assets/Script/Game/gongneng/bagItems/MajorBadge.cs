using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MajorBadge : UIBase,IPointerEnterHandler,IPointerExitHandler
{
    public Image iconbase;
    public GameObject lineBase;
    public Image lineActive;    //声望进度
    public Text linetrust;    
    public Transform messPos;
    public GameObject badgeAnimNode;

    //string b = "声望已经收集满了，去找村长升级徽章吧。";
    //string d = "获得{0}的知识。";//某某药剂/法术

    int curlevel;
    bool ismax;
    bool ishavebadge;

    public void initBadgeData()
    {
        var dat = PlayerManager.Instance.GetPlayerData();
        if (dat.isnewOpenBadge)   //初次动画
        {
            dat.isnewOpenBadge = false;
            //AnimationTool.playAnimation(badgeAnimNode, "");
        }
        //检查是否显示徽章
        ishavebadge = dat.ishaveBadge;
        if (dat.ishaveBadge)
            showbadgeStar(dat.workShopLevel,dat.trustNum,PlayerManager.Instance.getTrustLevelMax(dat.workShopLevel));
        else
            showbadgeNoStar();
    }


    void showbadgeNoStar()
    {
        //不显示累计声望
        iconbase.gameObject.SetActive(false);
        lineBase.gameObject.SetActive(false);
    }

    void showbadgeStar(int level,int curtrust,int trustmax)
    {//更新星级
        lineBase.gameObject.SetActive(true);
        linetrust.text = curtrust + "/" + trustmax;
        lineActive.rectTransform.sizeDelta = new Vector2(curtrust / trustmax * 200, 40);
        //lineActive.fillAmount = curtrust / trustmax;
        ismax = curtrust == trustmax;
        curlevel = level;

        //显示内容待定+++
        iconbase.gameObject.SetActive(true);
    }


    string getCurStateContext() {
        if (ishavebadge)
        {
            return string.Format(TranslateConfig.getTranslate(ConfigConst.tip_bagBadge_curstate), 1, 1, 1);
        }
        else
            return TranslateConfig.getTranslate(ConfigConst.tip_bagBadge_nobadge);
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        //PanelManager.Instance.showMessTip2(getCurStateContext(), messPos.position);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //PanelManager.Instance.hideMessTip();
    }
}
