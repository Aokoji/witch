using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEditor.VersionControl;
using UnityEngine;
using static GameManager;

public class TranslateConfig : AssetData
{
    public List<string> chinese = new List<string>();
    public List<string> english = new List<string>();

    public static bool isloaded;
    public static Dictionary<string, string> englishAsset { get; private set; }      //中文键
    public void init()
    {
        englishAsset = new Dictionary<string, string>();
        for (int i = 0; i < english.Count; i++)
        {
            englishAsset.Add(chinese[i], english[i]);
        }
        isloaded = true;
    }
    public static string getTranslate(string id)  //中文id
    {
        switch (curlanguage)
        {
            case language.english:
                if (englishAsset.ContainsKey(id))
                    return englishAsset[id];
                else
                    throw new Exception("not find" + id);
            default: return id;
        }
    }
    public static void Dispose()
    {
        englishAsset = null;
    }
}