using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Through_flower_random : UIBase
{
    void Start()
    {
        GetComponent<SpriteRenderer>().sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "flower"+Random.Range(1,6));
    }
}
