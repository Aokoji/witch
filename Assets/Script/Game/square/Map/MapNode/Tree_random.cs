using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tree_random : UIBase
{
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<SpriteRenderer>().sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), (Random.Range(0, 2) >= 1 ? "tree1" : "tree2"));
    }

}
