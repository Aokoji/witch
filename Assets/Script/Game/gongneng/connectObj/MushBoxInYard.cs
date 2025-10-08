using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//特殊组件在地图中
public class MushBoxInYard : MonoBehaviour
{
    public Transform messageBarPos;   //信息板
    public Vector2Int posFront;    //预设填好位置坐标

    int lastLoadDay;
    MapMushData _data;
    public void initData(MapMushData data)
    {
        _data = data;
    }
    public void checkGrowState()
    {
        int days = PlayerManager.Instance.GetDays();
        if (lastLoadDay < days)
        {
            lastLoadDay = days;
            bool israin = BoxManager.Instance.getTimesys().getRainy();
            if (_data.mushid > 0)
            {
                if (_data.nutNum >= _data.nutcost && _data.wetneed <= _data.wetNum && (_data.wetneed2 == 0 || (_data.wetneed2 > 0 && _data.wetNum <= _data.wetneed2)))
                {//水 下雨不消耗且+10
                    _data.growDay = Mathf.Min(_data.growNeedDay, _data.growDay + 1);
                    _data.nutNum -= _data.nutcost;
                    _data.wetNum = israin ? Mathf.Min(_data.wetNum + 10, 100) : Mathf.Max(0, _data.wetNum - _data.wetcost);
                    return;
                }
                else
                    _data.finScore = Mathf.Max(0, _data.finScore - 25);
            }
            if (israin)
                _data.wetNum = Mathf.Min(_data.wetNum + 10, 100);
            else
                _data.wetNum = Mathf.Max(0, _data.wetNum - 10);
        }
    }

    public bool checkItemCanUse(t_Item item)
    {
        if (item.type1 == (int)ITEM_TYPE.菌菇孢子 && _data.mushid == 0)
        {
            return true;
        }
        if (item.type2 == (int)ITEM_T2.shovel && _data.mushid > 0)
            return true;
        return false;
    }

    public void touchItem()
    {//被交互
        if(_data.mushid>0 && _data.growDay >= _data.growNeedDay)
        {
            //结果
            int a = Mathf.Max(1, _data.finScore / 25);
            BagManager.Instance.getItemBag(_data.finItemID,a, true, true);
            _data.reset();
            refreshPanel();
        }
    }
    public void useSth(t_Item item)
    {//被使用物品
        if (item.type1 == (int)ITEM_TYPE.菌菇孢子)
            _data.setSeed(item.id);
        if (item.type2 == (int)ITEM_T2.蘑菇营养剂)
            _data.nutNum = Mathf.Min(100, _data.nutNum + 20);
        if (item.type2 == (int)ITEM_T2.蘑菇干燥粉)
            _data.wetNum = Mathf.Max(0, _data.wetNum - 10);
        if (item.type2 == (int)ITEM_T2.water)
            _data.wetNum = Mathf.Min(100, _data.wetNum + 20);
        if (item.type2 == (int)ITEM_T2.shovel)
            _data.reset();
        refreshPanel();
    }
    void refreshPanel()
    {
        PanelManager.Instance.uitool.setMushBarShow(_data, messageBarPos.position);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            refreshPanel();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            PanelManager.Instance.uitool.setMushBarHide();
        }
    }
}
