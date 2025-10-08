using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;

public class ui_usetool : UIBase
{

    public override void initData()
    {
        mouseSkillSquare.gameObject.SetActive(false);
        isfind = false;
        playPosition = BoxManager.Instance.screenGap;
        EventAction.Instance.AddEventGather<int,int>(eventType.changeMap_II, onMapChanged);
    }

    #region 鼠标预设技能位置功能
    public Image mouseSkillSquare;  //鼠标预标点
    bool isfind;
    Vector2 playPosition;
    float findlength;
    public void setSkillFindState(float atklength) { findlength = atklength; isfind = true; mouseSkillSquare.gameObject.SetActive(true); }
    public void setSkillUnFindState() { isfind = false; mouseSkillSquare.gameObject.SetActive(false); }
    //给与玩家基点
    public void updatePlayerPosition(Vector2 pos) { playPosition = pos; }
    void findSkillToMouse()
    {
        Vector2 mouse = Input.mousePosition;
        float des = Vector2.Distance(mouse, playPosition);
        Vector2 finpos = playPosition + (mouse - playPosition).normalized * Mathf.Min(des, findlength);    //findlength
        mouseSkillSquare.rectTransform.anchoredPosition = finpos - BoxManager.Instance.screenGap;
    }
    //获取屏幕最终点
    public Vector2 getSkillToMouse()
    {
        return mouseSkillSquare.rectTransform.anchoredPosition + BoxManager.Instance.screenGap;
    }
    #endregion

    #region 蘑菇箱
    public Transform mushRoot;  //父级
    string FLOAT_BAR_PATH = "ui/common/useBar/";    //悬浮ui
    Mush_ui_FloatBar mushMess;  //和rect是同一个，方便赋值
    Image mushRect;
    bool ismushUpdate;
    Vector2 mushWorldPos;
    public void setMushBarShow(MapMushData dat, Vector2 pos)
    {
        if (mushMess == null)
        {
            var obj = AssetManager.loadAsset<GameObject>(FLOAT_BAR_PATH + "mushYardBar");
            var t = Instantiate(obj);
            t.transform.SetParent(mushRoot, false);
            mushMess = t.GetComponent<Mush_ui_FloatBar>();
            mushRect = mushMess.GetComponent<Image>();
        }
        mushMess.resetData(dat);
        mushWorldPos = pos;
        ismushUpdate = true;
        mushMess.gameObject.SetActive(true);
    }
    void updateMushBarPos()
    {
        mushRect.rectTransform.anchoredPosition = (Vector2)BoxManager.Instance.mainCamera.self.WorldToScreenPoint(mushWorldPos)-BoxManager.Instance.screenGap;
    }
    public void setMushBarHide()
    {
        ismushUpdate = false;
        if (mushMess != null)
            mushMess.gameObject.SetActive(false);
    }

    #endregion

    void onMapChanged(int a,int b)
    {
        //清理蘑菇板
        if (mushMess != null)
        {
            Destroy(mushMess);
            mushMess = null;
        }

    }
    private void Update()
    {
        if (isfind) findSkillToMouse();
        if (ismushUpdate) updateMushBarPos();
    }
}
