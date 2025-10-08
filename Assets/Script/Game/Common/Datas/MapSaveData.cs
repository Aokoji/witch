using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MapSaveData : BaseData
{
    public int id;
    public List<PlantData> plants;  //特存plant
    public List<PlantData> walls;



    public override void initdata()
    {
        base.initdata();
        plants = new List<PlantData>();
        walls = new List<PlantData>();
    }
}
[Serializable]
public class curstom_Vector2
{
    public curstom_Vector2(int a,int b)
    {
        x = a;y = b;
    }
    public int x;public int y;
}
