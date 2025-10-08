using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.Tilemaps;
using static UnityEngine.Rendering.DebugUI.Table;

public class Map_gengdi_Data
{
    public Vector2Int pos;
    public bool israind;
    public bool isUsed;

    public void setRain(bool israin, Tilemap map, RuleTile obj = null)
    {
        israind = israin;
        bool ishave = map.GetTile(new Vector3Int(pos.x, pos.y)) != null;
        if (israin)
        {
            if (!ishave)
                map.SetTile(new Vector3Int(pos.x, pos.y), obj);
        }
        else
        {
            if (ishave)
                map.SetTile(new Vector3Int(pos.x, pos.y), null);
        }
    }
}
