using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using customEvent;
using static UnityEditor.PlayerSettings;
using menupageName;

public class BagPanel : PanelChildBase
{
    public GameObject nodesParent;     //背包框的
    Dictionary<int, Dictionary<int, ui_itemNodeFloat>> nodeDic;

    public Image topdrag;
    public MajorBadge badge;
    public ui_itemNodeEquip[] equipNode;   //3个 依次为 项链，戒指，护符
    //int[] heightconst = { 240, 320, 400 };

    bool IsMoveItem;    //物品跟随鼠标移动图片（操作物品

    public override void init()
    {
        topdrag.gameObject.SetActive(false);
        //dragimg.gameObject.SetActive(false);
        nodeDic = new Dictionary<int, Dictionary<int, ui_itemNodeFloat>>();
        //设置格式
        var pdata = PlayerManager.Instance.GetPlayerData();
        #region 自动计算高度
        //之前是隐藏 并且自动计算高度  现在只显示锁定了  代码先留着怕忘了
        /*
        if (level <= 3)
        {
            background.sizeDelta = new Vector2(800, heightconst[level - 1]);
        }
        else
        {
            background.sizeDelta = new Vector2(800, heightconst[heightconst.Length-1]);
        }*/
        #endregion
        //初始化数据
        int col = 0;
        int row = 0;
        var list = BagManager.Instance.baglist;
        ui_itemNodeFloat[] nodes = nodesParent.GetComponentsInChildren<ui_itemNodeFloat>(true);
        for (int i = 0; i < nodes.Length; i++)
        {
            nodes[i].initData();
            col = i % 9;
            row = i / 9;
            if (row > pdata.baglevel)
                nodes[i].setClosed();
            else
            {
                if (!nodeDic.ContainsKey(row))
                    nodeDic[row] = new Dictionary<int, ui_itemNodeFloat>();
                if (list.ContainsKey(row) && list[row].ContainsKey(col))
                {
                    nodes[i].setData(list[row][col], onChooseOne);
                }
                else
                {
                    nodes[i].setNone(row, col, onChooseOne);
                }
                nodeDic[row][col] = nodes[i];
            }
        }
        badge.initBadgeData();
        //初始化装备
        equipNode[0].initData(onChooseEquip, ITEM_T2.宝石项链);
        equipNode[1].initData(onChooseEquip, ITEM_T2.黄铜戒指);
        equipNode[2].initData(onChooseEquip, ITEM_T2.护身符);
        equipNode[0].setData(pdata.equipNeck);
        equipNode[1].setData(pdata.equipRing);
        equipNode[2].setData(pdata.equipAmulet);
    }

    Vector2 mousepos;
    private void Update()
    {
        if (IsMoveItem)
        {
            mousepos = Input.mousePosition;
            topdrag.rectTransform.anchoredPosition = mousepos - BoxManager.Instance.screenGap;
            //topdrag.rectTransform.anchoredPosition = BoxManager.Instance.getCameraUIMousePosition(mousepos);
            //mousepos = BoxManager.Instance.cameraUI.ScreenToWorldPoint(mousepos);
            //topdrag.transform.position = mousepos;
            //mousepos = topdrag.transform.localPosition;
            //mousepos.z = 0;
            //topdrag.transform.localPosition = mousepos;
        }
    }
    ui_itemNodeFloat curDrag;       //当前被拖拽的item
    ui_itemNodeEquip curequip;      //当前拖拽装备（从装备槽
    void onChooseOne(ui_itemNodeFloat d)
    {
        if (curequip != null)
        {//如果装备有则为脱下装备
            if (d.getBagData() != null)
            {
                //检查是否可交换   互换装备
                if (d.getBagData().equip.stype == curequip.getEquipType())
                {
                    var result = BagManager.Instance.changeOutForce(d.row, d.col, curequip.getBagdata());
                    d.setData(BagManager.Instance.getCurBagPos(d.row, d.col), onChooseOne);
                    d.letChangeMessBar();
                    curequip.takeOnEquip(result);
                }
                else
                {
                    curequip.refresh();
                    PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_equipToBagChangeError));
                }
            }
            else
            {//直接脱
                BagManager.Instance.changeOutForce(d.row, d.col, curequip.getBagdata());
                d.setData(BagManager.Instance.getCurBagPos(d.row, d.col), onChooseOne);
                d.letChangeMessBar();
                curequip.takeOffEquip();
            }
            curequip = null;
            topdrag.gameObject.SetActive(false);
            IsMoveItem = false;
            return;
        }
        if (curDrag == null)
        {
            if (d.getBagData() == null) return;
            curDrag = d;
            topdrag.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), curDrag.getItemData().iconname);
            topdrag.gameObject.SetActive(true);
            mousepos = Input.mousePosition;
            topdrag.rectTransform.anchoredPosition = mousepos - BoxManager.Instance.screenGap;
            IsMoveItem = true;
            d.letClickState(true);
            d.letItemHide();
        }
        else
        {
            //交换数据
            if (d.getBagData() != null)
            {
                Vector2Int from = new Vector2Int(curDrag.row, curDrag.col);
                Vector2Int target = new Vector2Int(d.row, d.col);
                BagManager.Instance.changeTwo(curDrag.getBagData(), d.row, d.col);
                curDrag.setData(BagManager.Instance.getCurBagPos(from.x, from.y), onChooseOne);
                d.setData(BagManager.Instance.getCurBagPos(target.x, target.y), onChooseOne);
            }
            else
            {
                Vector2Int target = new Vector2Int(d.row, d.col);
                BagManager.Instance.changeTwo(curDrag.getBagData(), d.row, d.col);
                curDrag.clearData();
                d.setData(BagManager.Instance.getCurBagPos(target.x, target.y), onChooseOne);
            }
            d.letChangeMessBar();
            curDrag.letClickState(false);
            curDrag = null;
            topdrag.gameObject.SetActive(false);
            IsMoveItem = false;
        }
    }
    void onChooseEquip(ui_itemNodeEquip d)
    {
        if (curDrag != null)
        {//装备
            if (curDrag.getBagData().equip != null && curDrag.getBagData().itemType2 == (int)d.getEquipType())
            {//满足装备条件
                if (d.getBagdata() == null)
                {//直接装备
                    d.takeOnEquip(curDrag.getBagData());
                    BagManager.Instance.deleteOneItem(curDrag.getBagData().id);
                    curDrag.clearData();
                    d.letChangeMessBar();
                }
                else
                {//交换装备
                    var result = BagManager.Instance.changeOutForce(curDrag.row, curDrag.col, d.getBagdata());
                    curDrag.setData(BagManager.Instance.getCurBagPos(curDrag.row, curDrag.col), onChooseOne);
                    d.takeOnEquip(result);
                    d.letChangeMessBar();
                }
            }
            else
            {
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_equipToBagChangeError));
                curDrag.refresh();
            }
            curDrag.letClickState(false);
            curDrag = null;
            topdrag.gameObject.SetActive(false);
            IsMoveItem = false;
            return;
        }
        if (curequip == null)
        {
            if (d.getBagdata() == null) return;
            curequip = d;
            topdrag.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), curequip.getBagdata().icon);
            topdrag.gameObject.SetActive(true);
            mousepos = Input.mousePosition;
            topdrag.rectTransform.anchoredPosition = mousepos - BoxManager.Instance.screenGap;
            IsMoveItem = true;
            d.letItemHide();
        }
        else
        {
            //乱搞
            curequip.refresh();
            curequip = null;
            topdrag.gameObject.SetActive(false);
            IsMoveItem = false;
        }
    }
    //拖拽取消
    void chooseRelease()
    {
        curDrag.refresh();
        curDrag.letClickState(false);
        curDrag = null;
        topdrag.gameObject.SetActive(false);
        IsMoveItem = false;
    }

    //拖拽代码   暂时不用了 变量先留着都是局部变量
    /*
    

    void onEnterOne(int r,int c)
    {
        curR = r;
        curC = c;
    }
    void onExitOne(int r, int c)
    {
        if (curR==r&&curC==c)
        {
            curR = -1;
            curC = -1;
        }
    }
    void onDragOne(BagData d)
    {
        curDrag = BagManager.Instance.baglist[d.row][d.colum];
    }
    void onReleaseOne(Action callback)
    {
        topdrag.gameObject.SetActive(false);
        if (curR != -1)
        {
            var onobj = BagManager.Instance.getCurBagPos(curR, curC);
            if (onobj==null || onobj!=null && onobj.id != curDrag.id)
            {//交换
                int rr = curDrag.row;
                int cc = curDrag.colum;
                BagManager.Instance.changeTwo(curDrag, curR, curC);
                var res = BagManager.Instance.getCurBagPos(rr, cc);
                if (res != null)
                    nodeDic[rr][cc].setData(res,true);
                else
                    nodeDic[rr][cc].init();
                nodeDic[curR][curC].setData(BagManager.Instance.getCurBagPos(curR, curC),true);
            }
            else
                callback?.Invoke();
        }
        else
            callback?.Invoke();
        curDrag = null;
    }
    private void ondrag()
    {
        topdrag.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), curDrag.icon);
        topdrag.gameObject.SetActive(true);
        Vector3 pos = Input.mousePosition;
        //pos = Camera.main.ScreenToWorldPoint(pos);
        pos = BoxManager.Instance.mainCamera.self.ScreenToWorldPoint(pos);
        pos.z = 0;
        topdrag.transform.position = pos;
    }
    */
}
