using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_plotGift_Pop : UIBase
{
    public GameObject childPrefab;
    public UITool_ScrollView scroll;
    public Text titleText;

    public Button confirmBtn;
    public Button closeBtn;

    bool iscreated;

    public void initData(Action<int> success,Action backaction)
    {
        childPrefab.gameObject.SetActive(false);
        iscreated = false;
        confirmBtn.onClick.AddListener(() =>
        {
            PanelManager.Instance.showTips2(TranslateConfig.getTranslate(ConfigConst.tip_TalkGift_ConfirmGift), () =>
            {
                success(curchoose.getBagData().id);
            });
        });
        closeBtn.onClick.AddListener(() => { backaction(); });
        scroll.initConfig(childPrefab);
    }
    ui_itemNodeChoose curchoose;
    public void resetShowList()
    {
        confirmBtn.gameObject.SetActive(false);
        if (curchoose != null)
            curchoose.setChoose(false);
        curchoose = null;

        if (iscreated)
            return;
        scroll.recycleAll();
        titleText.text = TranslateConfig.getTranslate(ConfigConst.txt_TalkGift_Title);
        iscreated = true;
        var dat = BagManager.Instance.bagitem;
        foreach(var i in dat)
        {
            if (i.Value.itemType1 == (int)ITEM_TYPE.任务物品)
                continue;
            curchoose = scroll.addItemDefault().GetComponent<ui_itemNodeChoose>();
            curchoose.initData(onchooseclick);
            curchoose.setData(i.Value);
        }
        curchoose = null;
        scroll.reCalculateHeigh();
    }
    void onchooseclick(ui_itemNodeChoose node)
    {
        if (curchoose != null)
            curchoose.setChoose(false);
        confirmBtn.gameObject.SetActive(true);
        curchoose = node;
        curchoose.setChoose(true);
    }

}
