using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Map_WildItem_Ctrl : MonoBehaviour
{//控制当前地图的野外采集物（植物，地块，虫）

    Dictionary<int, Dictionary<int, int>> wildDic;

    public void initData()
    {
        wildDic = new Dictionary<int, Dictionary<int, int>>();
        //读取，完全读取
        setNewDayItems();
    }
    public void enterMapRefresh()
    {

    }
    //获取挖地
    public int getDigHole(int x,int y)
    {
        return 0;
    }

    public bool setTakeWild(int x,int y)
    {

        return true;
    }

    void setNewDayItems()
    {//评估   密度，重新生成一些,之前存留某些采集物

    }
}

public class wildData
{

}
