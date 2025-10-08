using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class calculateTool
{

    public void initData()
    {

    }

    //判断做饭成品
    public static int cookCalcu(List<int> idlist, int fire)
    {
        int fin = 0;
        List<cookTake> takelist = new List<cookTake>();
        foreach(var i in idlist)
        {
            cookTake aa = new cookTake();
            aa.id = i; aa.type2 = Config_t_Item.getOne(i).type2; aa.used = false;
            takelist.Add(aa);
        }
        bool match1 = false;
        bool match2 = false;
        bool match3 = false;
        bool compa = false;
        bool allused;

        foreach (var i in Config_t_Cook._data)
        {
            //第一步 过筛火候
            if (i.Value.fire != fire) continue;

            match1 = i.Value.idone == 0;
            match2 = i.Value.idtwo == 0;
            match3 = i.Value.idthree == 0;
            compa = false;
            allused = true;

            foreach (var k in takelist)
            {
                k.reset();
                if (!match1 && i.Value.idone == k.id)
                {
                    match1 = true;
                    k.setuse();
                    continue;
                }
                if (!match2 && i.Value.idtwo == k.id)
                {
                    match2 = true;
                    k.setuse();
                    continue;
                }
                if (!match3 && i.Value.idthree == k.id)
                {
                    match3 = true;
                    k.setuse();
                    continue;
                }
            }
            //兼容判断
            if (i.Value.compatible != 0)
            {
                foreach (var k in takelist)
                {
                    if (!k.used)
                        if (k.type2 == i.Value.compatible)
                        {
                            k.setuse();
                            compa = true;
                            break;
                        }
                }
            }
            else compa = true;
            //最终判断（当此食谱
            if(match1 && match2 && match3 && compa)
            {
                //满足食谱
                foreach (var k in takelist)
                {
                    if (!k.used)
                    {
                        allused = false;
                        break;
                    }
                }

                if (allused)
                    fin = i.Value.connectid;
            }
        }
        if (fin == 0)
        {
            //没找到  判断综合料理
            List<int> cooktype = new List<int>();   //存储食物类
            foreach(var i in takelist)
            {

            }
        }

        return fin;
    }
    class cookTake  //临时类  记录菜谱比对状态
    {
        public int id;
        public int type2;
        public bool used;
        public void setuse() { used = true; }
        public void reset() { used = false; }
    }
}
