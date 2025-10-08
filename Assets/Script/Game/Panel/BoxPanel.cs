using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

public class BoxPanel : PanelBase
{
    public RectTransform background;        //仓库box
    public RectTransform backgroundBag;     //背包box
    public ui_itemNode[] nodes;
    public Dictionary<int, Dictionary<int, ui_itemNode>> nodeDic;

    public ui_itemNode[] nodesbag;
    public Dictionary<int, Dictionary<int, ui_itemNode>> nodeDicbag;    //背包横竖的node+数据
    public GameObject bag3;     // 3  4拓展栏
    public GameObject bag4;

    public Button back;
    public Button backbg;
    public Image topdrag;

    int curpage;    //当前鼠标页 仓库/背包
    int curR;
    int curC;
    BagData curDrag;
    int[] heightconst = { 300, 380, 460 };      //背包
    /*
    public override void init()
    {
        curR = -1;
        curC = -1;
        curpage = 0;
        topdrag.gameObject.SetActive(false);
        //dragimg.gameObject.SetActive(false);
        nodeDic = new Dictionary<int, Dictionary<int, ui_itemNode>>();
        nodeDicbag = new Dictionary<int, Dictionary<int, ui_itemNode>>();

        initBoxList();
        initBagList();
        back.onClick.AddListener(closeui);
        backbg.onClick.AddListener(closeui);
    }
    void initBoxList()
    {
        //初始化仓库数据
        //node转化为列表
        int col = 0;
        int row = 0;
        for (int i = 0; i < nodes.Length; i++)
        {
            nodes[i].dragstartAction = onDragOne;
            nodes[i].dragendAction = onReleaseOne;
            nodes[i].mouseenterAction = onEnterOne;
            nodes[i].mouseexitAction = onExitOne;
            nodes[i].dragAction = ondrag;

            col = i % 9;
            row = i / 9;
            if (!nodeDic.ContainsKey(row))
                nodeDic[row] = new Dictionary<int, ui_itemNode>();
            nodes[i].specialTag = 0;
            nodes[i].init(row, col, false);
            nodeDic[row][col] = nodes[i];
        }
        //引入数据
        var list = PlayerManager.Instance.GetPlayerData().wareItem;
        foreach (var i in list)
        {
            nodeDic[i.row][i.colum].setData(i, true, false);
        }
    }
    //bag
    void initBagList()
    {
        int level = PlayerManager.Instance.GetPlayerData().baglevel;
        if (level <= 3)
        {
            backgroundBag.sizeDelta = new Vector2(800, heightconst[level - 1]);
        }
        else
        {
            backgroundBag.sizeDelta = new Vector2(800, heightconst[heightconst.Length - 1]);
            //特殊页签+++
        }
        int col = 0;
        int row = 0;
        var list = BagManager.Instance.baglist;
        for (int i = 0; i < nodesbag.Length; i++)
        {
            nodesbag[i].dragstartAction = onDragOne;
            nodesbag[i].dragendAction = onReleaseOne;
            nodesbag[i].mouseenterAction = onEnterOneBag;
            nodesbag[i].mouseexitAction = onExitOneBag;
            nodesbag[i].dragAction = ondrag;
            if (i >= 18)
            {
                if (level < 2)
                {
                    bag3.SetActive(false);
                    bag4.SetActive(false);
                    break;
                }
                if (i >= 27)
                {
                    if (level < 3)
                    {
                        bag4.SetActive(false);
                        break;
                    }
                }
            }
            col = i % 9;
            row = i / 9;
            if (!nodeDicbag.ContainsKey(row))
                nodeDicbag[row] = new Dictionary<int, ui_itemNode>();
            if (list[row].ContainsKey(col))
            {
                nodesbag[i].setData(list[row][col], true);
            }
            else
            {
                nodesbag[i].init(row, col);
            }
            nodeDicbag[row][col] = nodesbag[i];
        }
    }


    int saveDrag;   //记录从哪里drag的
    void onChooseOne()
    {

    }
    void onEnterOne(int r, int c)
    {
        curR = r;
        curC = c;
        curpage = 0;    //仓库
    }
    void onExitOne(int r, int c)
    {
        if (curR == r && curC == c && curpage==0)
        {
            curR = -1;
            curC = -1;
        }
    }
    void onEnterOneBag(int r,int c)
    {
        curR = r;
        curC = c;
        curpage = 1;
    }
    void onExitOneBag(int r, int c)
    {
        if (curR == r && curC == c && curpage==1)
        {
            curR = -1;
            curC = -1;
        }
    }

    void onDragOne(BagData d)
    {
        saveDrag = curpage;
        if (curpage == 0)
        {
            //仓库
            curDrag = d;
        }
        else
        {
            curDrag = BagManager.Instance.baglist[d.row][d.colum];
        }
      
    }
    //callback拖拽没生效，重新显示临时隐藏的图标
    void onReleaseOne(Action callback)
    {
        topdrag.gameObject.SetActive(false);
        if (curR != -1)
        {
            //当前松手在哪个
            if (saveDrag==0)
            {
                if (curpage == 0)
                {
                    //同仓库传递
                    boxToBox(callback);
                }
                else
                {
                    //仓库传背包
                    boxToBag(callback);
                }
            }
            else
            {
                if (curpage == 0)
                {
                    //背包传仓库
                    bagToBox(callback);
                }
                else
                {
                    //背包调换
                    bagToBag(callback);
                }
            }
        }
        else
            callback?.Invoke();
        curDrag = null;
    }

    void bagToBox(Action action)
    {//背包传仓库
        ui_itemNode ishave = null;  //仓库同id
        ui_itemNode isenough = null;    //仓库空位
        foreach(var i in nodeDic)
        {
            foreach(var k in i.Value)
            {
                if (isenough==null && k.Value._data == null)
                    isenough = k.Value;
                if (k.Value._data!=null && k.Value._data.id == curDrag.id)
                {
                    ishave = k.Value;
                    break;
                }
            }
            if (ishave!=null)
                break;
        }
        if (ishave!=null)
        {
            ishave._data.num += curDrag.num;
            BagManager.Instance.deleteOne(curDrag.row, curDrag.colum);
            nodeDicbag[curDrag.row][curDrag.colum].init(true);
            ishave.refresh();
        }
        else
        {
            if (isenough!=null)
            {
                //有空位
                int rr = curDrag.row;
                int cc = curDrag.colum;
                curDrag.row = isenough.row;
                curDrag.colum = isenough.col;
                isenough.setData(curDrag, true, false);
                BagManager.Instance.deleteOne(rr, cc);
                nodeDicbag[rr][cc].init(true);
            }
            else
            {
                action();
                PanelManager.Instance.showTips3("仓库已满");
            }
        }
    }
    void boxToBox(Action action)
    {
        var tnode = nodeDic[curR][curC];
        if (tnode._data == null)
        {
            //挪动
            int rr = curDrag.row;
            int cc = curDrag.colum;
            curDrag.row = tnode.row;
            curDrag.colum = tnode.col;
            tnode.setData(curDrag, true, false);
            nodeDic[rr][cc].init(false);
        }
        else
        {
            //交换
            int rr = curDrag.row;
            int cc = curDrag.colum;
            var inode = tnode._data;
            inode.row = rr;
            inode.colum = cc;
            curDrag.row = curR;
            curDrag.colum = curC;
            tnode.setData(curDrag, true, false);
            nodeDic[rr][cc].setData(inode, true, false);
        }
    }
    void boxToBag(Action action)
    {
        bool result = BagManager.Instance.getItemBag(curDrag.id, curDrag.num);
        if (result)
        {
            //添加成功  刷新背包
            nodeDic[curDrag.row][curDrag.colum].init(false);
            initBagList();
        }
        //添加失败  无事发生
    }
    void bagToBag(Action action)
    {
        int rr = curDrag.row;
        int cc = curDrag.colum;
        BagManager.Instance.changeTwo(curDrag, curR, curC);
        var res = BagManager.Instance.getCurBagPos(rr, cc);
        if (res != null)
            nodeDicbag[rr][cc].setData(res, true, true);
        else
            nodeDicbag[rr][cc].init(true);
        nodeDicbag[curR][curC].setData(BagManager.Instance.getCurBagPos(curR, curC), true);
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

    void closeui()
    {
        //savedata
        List<BagData> list = new List<BagData>();
        foreach(var i in nodeDic)
        {
            foreach(var k in i.Value)
            {
                if (k.Value._data != null)
                    list.Add(k.Value._data);
            }
        }
        PlayerManager.Instance.GetPlayerData().wareItem = list;
        //刷新header
        PanelManager.Instance.getheader().resetBottomBar();
        EventAction.Instance.TriggerAction(eventType.onFClose);
        PanelManager.Instance.DisposePanel();
    }*/
}
