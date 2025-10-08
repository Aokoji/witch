using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Text;

public class AssetCreateTool : Editor
{
    //根据cs文件生成asset
    //static string csharpPath = "/Script/Game/Common/Datas/";
    static string assetPath0 = "Assets/Resources/config/npcdata/";

    static string createName = "asset_mapSquare.asset";
    static string className = "Config_n_MapSquareNav";
    //

    //创建出来然后自己填东西
    [MenuItem("datatool/makeAssetCustomCreater自定义asset数据")]
    public static void makeAssetCustomCreater()
    {
        ScriptableObject asset = CreateInstance(className);
        AssetDatabase.CreateAsset(asset, assetPath0+ createName);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
