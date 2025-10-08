using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;
using System;

#if UNITY_EDITOR
public class LoadDataFromExcel: Editor
{
    static string defaultPath = "Data/Config";  //excel表


    //只用来创建CSharp 因为数据需要编译好的cs文件

    public static void createDefaultPathDataCSharp1()
    {
        DirectoryInfo direct = new DirectoryInfo(defaultPath);
        FileInfo[] files = direct.GetFiles("*", SearchOption.AllDirectories);
        FileStream file;
        for (int i = 0; i < files.Length; i++)
        {
            file = File.Open(files[i].FullName,FileMode.Open,FileAccess.Read,FileShare.Read);
            
        }
        
    }


    //读取普通的config配置
    //[MenuItem("datatool/readStaticConfig(读取静态配置)")]
    public static void readConfigData()
    {
        DirectoryInfo direct = new DirectoryInfo(defaultPath);
        FileInfo[] files = direct.GetFiles("*", SearchOption.AllDirectories);
        StreamReader file;
        string str;
        string[] context;
        for (int i = 0; i < files.Length; i++)
        {
            file = File.OpenText(files[i].FullName);

            while ((str = file.ReadLine()) != null)
            {
                context = str.Split(',');

            }
        }

    }
}

#endif
