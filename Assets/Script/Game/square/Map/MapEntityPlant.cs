using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapEntityPlant : MapEntityNode
{
    public GameObject muxiIcon;

    bool ismuxi;

    public override bool refreshNewDay() //方法自行获取day //返回是否需要删除
    {
        //结算数据
        if (plantdata.plantType == (int)E_PLANTTYPE.plant)
        {
            //虫水判断
            if (plantdata.raind && (plantdata.muxiDay == 0 || (plantdata.muxiDay > 0 && plantdata.muxiDay != plantdata.growDay)))
                plantdata.growDay++;

            if (plantdata.muxiDay > 0 && plantdata.muxiDay == plantdata.growDay)
            {//生虫那天
                ismuxi = true;
                AnimationTool.playAnimation(muxiIcon, "popoTagFloat");
            }
            else
            {
                ismuxi = false;
                muxiIcon.SetActive(false);
            }

            if (plantdata.growDay >= seeddata.growtime1)
                if (plantdata.growDay >= seeddata.growtime2)
                    if (plantdata.growDay >= seeddata.growtime3)//结果图
                        body.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), seeddata.icon4);
                    else//植株
                        body.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), plantdata.iscompleted?seeddata.continueIcon:seeddata.icon3);
                else//发芽
                    body.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), seeddata.icon2);
            else//种子状态
                body.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), seeddata.icon1);
            gameObject.SetActive(true);
        }
        plantdata.raind = false;
        if (plantdata.plantType == (int)E_PLANTTYPE.hole || plantdata.plantType == (int)E_PLANTTYPE.rehole)
            return true;
        return false;
    }

    public override bool takenWithNode()
    {
        if (plantdata.growDay >= seeddata.growtime3)
        {
            //收获动画
            BagManager.Instance.getItemBag(seeddata.finalItem, seeddata.finalNum, true, true);
            if (seeddata.isWilt)  //是否枯萎
            {

            }
            else if (seeddata.iscontinue)//是否连续收获
            {
                body.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), seeddata.continueIcon);
                plantdata.iscompleted = true;
                plantdata.growDay = seeddata.growtime2;
            }
            else
            {
                backObjectAction(this);
            }
            return true;
        }
        return false;
    }


    int muxiHardIndex = 20; //严重虫害开启参考主线
    int muxiRandGap = 2;//12;   //概率基数  0-11
    int muxiRandHardGap = 8;    //严重基数  0-7
    protected override void setMuxiNum()
    {
        var a = Random.Range(0, muxiRandGap);
        if (a == 0)
        {
            if ((seeddata.growtime3 - 1) >= seeddata.growtime1)
                plantdata.muxiDay = Random.Range(seeddata.growtime1, seeddata.growtime3 - 1);
            if (plantdata.muxiDay > 0)
            {//计算严重程度
                plantdata.muxiLevel = 0;
                if(PlayerManager.Instance.getMainIndex()>= muxiHardIndex)
                {//有严重害虫
                    int b = Random.Range(0, muxiRandHardGap);
                    if (b == 0) { plantdata.muxiLevel = 1; }
                }
            }
        }
        muxiIcon.SetActive(false);
    }
    public override void useSth(t_Item item)
    {
        if (item.type2 == (int)ITEM_T2.除虫剂)
        {
            if (plantdata.muxiDay > 0 && plantdata.muxiDay == plantdata.growDay && plantdata.muxiLevel==0)
            {
                plantdata.muxiDay = 0;
                muxiIcon.SetActive(false);
            }
        }
        if (item.type2 == (int)ITEM_T2.功能药剂)
        {
            if (item.id == 67)//除虫药
            {
                if (plantdata.muxiDay > 0 && plantdata.muxiDay == plantdata.growDay)
                {
                    plantdata.muxiDay = 0;
                    plantdata.muxiLevel = 0;
                    muxiIcon.SetActive(false);
                }
            }
        }
    }
    public override bool checkSthCanUse(t_Item item)
    {
        if (item.type2 == (int)ITEM_T2.除虫剂)
        {
            if(plantdata.muxiDay>0 && plantdata.muxiDay==plantdata.growDay && plantdata.muxiLevel == 0)
                return true;
        }
        if (item.id == 67)//除虫药
        {
            if (plantdata.muxiDay > 0 && plantdata.muxiDay == plantdata.growDay)
                return true;
        }
        return false;
    }
    public override void reshow() {
        AnimationTool.playAnimation(muxiIcon, "popoTagFloat");
        gameObject.SetActive(true);
    }
}
