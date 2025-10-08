using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class QuestData:BaseData
{
    public int guid;
    public t_Quest _data;
    //拆解数据
    public List<int> needID;
    public List<int> needNum;
    public List<int> rewardID;
    public List<int> rewardNum;
    public List<int> compCounts; //完成数量 针对非背包物品计数
    public List<int> talkExtra;     //多人谈话


    public int createDay;   //任务被创建日期
    public int takeDate;    //接取日期
    public int signPos; //任务栏位置
    public bool isRed;  //是否提示
    public int npcid;

    public bool isfinish;   //强制完成标识

    public QuestData(int gid,int id)
    {
        guid = gid;
        _data = Config_t_Quest.getOne(id);
        compCounts = new List<int>() { 0, 0, 0, 0 };
        needID = new List<int>();
        needNum = new List<int>();
        rewardID = new List<int>();
        rewardNum = new List<int>();
        talkExtra = new List<int>();

        if (_data.targetNum != "")
        {
            var tNums = _data.targetNum.Split('|');
            var tIDs = _data.targetID.Split('|');
            for (int i = 0; i < 4; i++)
            {
                if (i < tNums.Length)
                {
                    needNum.Add(int.Parse(tNums[i]));
                    needID.Add(int.Parse(tIDs[i]));
                }
                else
                    break;
            }
        }
        if (_data.rewardID != "")
        {
            var tNums = _data.rewardNum.Split('|');
            var tIDs = _data.rewardID.Split('|');
            for (int i = 0; i < 4; i++)
            {
                if (i < tNums.Length)
                {
                    rewardNum.Add(int.Parse(tNums[i]));
                    rewardID.Add(int.Parse(tIDs[i]));
                }
                else
                    break;
            }
        }
        if (_data.talkExtraPlot != "")
        {
            var tIDs = _data.talkExtraPlot.Split('|');
            foreach (var i in tIDs)
                talkExtra.Add(int.Parse(i));
        }

    }
}
