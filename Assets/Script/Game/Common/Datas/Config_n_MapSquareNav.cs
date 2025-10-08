using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//地图方向指引
public class Config_n_MapSquareNav : AssetData
{//中心控制站，不需要实体持有
	public List<N_npcmapSquareData> asset = new List<N_npcmapSquareData>();
	public void addContent(N_npcmapSquareData item)
	{
		asset.Add(item);
	}
	public static bool isloaded;
	public static Dictionary<int, N_npcmapSquareData> _data { get; private set; }
	public void init()
	{
		_data = new Dictionary<int, N_npcmapSquareData>();
		for (int i = 0; i < asset.Count; i++)
		{
			_data.Add(asset[i].id, asset[i]);
		}
		asset = null;
		isloaded = true;
	}
	public static N_npcmapSquareData getOne(int id)
	{
		if (_data.ContainsKey(id))
			return _data[id];
		else
			throw new Exception("not find" + id);
	}
	public static void Dispose()
	{
		_data = null;
	}
}
[Serializable]
public class N_npcmapSquareData
{//地图索引参考
    public int id;      //mapid
	public List<int> enterid;   //移动点
	public List<int> targetMapid;   //移动后mapid		//用目标id下标查移动点
	public List<N_ImportantSquare> houseid;       //重要区域id
    public List<Vector2> walkRoad;  //可走路坐标
}
[Serializable]
public class N_ImportantSquare
{
	public int id;
	public int sname;
	public Vector2 pos;
	public int tohouse;	
}