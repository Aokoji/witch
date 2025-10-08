using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;
#if UNITY_EDITOR
public class TranslaterAssetTool : Editor
{
    static string transPath = "Data";   //csv文件路径
    static string assetPath = "Assets/Resources/config/";   //存放asset路径

    //TranslateConfig 是config实体文件

    //读取翻译文件(生成asset注入TranslateConfig
    [MenuItem("datatool/translateAssetTool 转换翻译文件")]
    public static void loadTranslateAsset()
    {
        transfor();
    }

    static void transfor()
    {
        DirectoryInfo direct = new DirectoryInfo(transPath);
        FileInfo[] files = direct.GetFiles("Translater.csv", SearchOption.TopDirectoryOnly);
        var file = files[0];
        string localpath = file.FullName;

        StreamReader sr;
        if (File.Exists(localpath))
            sr = File.OpenText(localpath);
        else
        {
            Debug.LogError("读取静态翻译数据异常!!!!" + localpath);
            return;
        }
        string filename = file.Name.Replace(".csv", "");
        string filepath = assetPath + filename + "_data.asset";
        string str;
        int index = 0;

        TranslateConfig asset = new TranslateConfig();

        while ((str = sr.ReadLine()) != null)
        {
            //跳过前三行
            if (index < 3)
            {
                index++;
                continue;
            }
            string[] context = str.Split(',');
            asset.chinese.Add(context[0]);
            asset.english.Add(context[1]);
        }
        if (File.Exists(filepath))
            AssetDatabase.DeleteAsset(filepath);
        AssetDatabase.CreateAsset(asset, filepath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        if (sr != null)
        {
            sr.Close();
            sr.Dispose();
        }
    }

}
#endif
