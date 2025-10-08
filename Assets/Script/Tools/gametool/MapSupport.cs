using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

//格子地图  录入坐标辅助工具
public class MapSupport : MonoBehaviour
{
    public Tilemap tileroad;
    //地图可行位置（ai寻路
    protected Dictionary<int, Dictionary<int, bool>> mapmess;
    //获取地图可行（ai寻路
    public bool getAIPos(int r, int c) 
    { 
        if (mapmess.ContainsKey(r) && mapmess[r].ContainsKey(c) && mapmess[r][c]) 
            return true; 
        else 
            return false; 
    }

    public void initVecs()
    {
        var mapdata = MapManager.Instance.getCurMap();
        mapmess = new Dictionary<int, Dictionary<int, bool>>();
        Vector3Int pos = new Vector3Int();
        for(int i = -mapdata.mPaddingL; i < mapdata.mPaddingR; i++)
        {
            for(int k = -mapdata.mPaddingB; k < mapdata.mPaddingT; k++)
            {
                pos.x = i;
                pos.y = k;
                if (tileroad.GetTile(pos) != null)
                {
                    if (!mapmess.ContainsKey(i))
                        mapmess[i] = new Dictionary<int, bool>();
                    mapmess[i][k] = true;
                }
            }
        }
        tileroad.gameObject.SetActive(false);
    }
}
