using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Config_n_NpcCommon : AssetData
{
	public List<N_npcData> asset = new List<N_npcData>();
	public void addContent(N_npcData item)
	{
		asset.Add(item);
	}
	public static bool isloaded;
	public static Dictionary<int, N_npcData> _data { get; private set; }
	public void init()
	{
		_data = new Dictionary<int, N_npcData>();
		for (int i = 0; i < asset.Count; i++)
		{
			_data.Add(asset[i].id, asset[i]);
		}
		asset = null;
		isloaded = true;
	}
	public static N_npcData getOne(int id)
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
public class N_npcData
{
    //npc行为模式
    public int id;  //序号
    public int npcid;
}
