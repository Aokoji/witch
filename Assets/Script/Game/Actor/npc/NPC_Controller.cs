using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;

public class NPC_Controller : NPC_Base
{
    //拿到路线，分析路线
    //索引过去

    public TextMesh textsname;

    int actingEvent;    //正在任务

    protected override void initNpcData()
    {
        base.initNpcData();
        textsname.text = _data.sname;
    }

    //监听时间变化
    protected override void timechanged(int hour,int half)
    {
        /*if(hour==10 && half == 0)
        {
            mapmess.Clear();
            var dat = Config_n_MapSquareNav.getOne(MapManager.Instance.getCurMap().mapid);
            foreach(var i in dat.walkRoad)
            {
                if (!mapmess.ContainsKey((int)i.x))
                    mapmess[(int)i.x] = new Dictionary<int, bool>();
                mapmess[(int)i.x][(int)i.y] = true;
            }
            transform.position = dat.houseid[0].pos;
            fundAction(transform.position, dat.houseid[1].pos);
        }*/

    }

}
