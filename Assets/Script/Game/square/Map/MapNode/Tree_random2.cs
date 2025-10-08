using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tree_random2 : UIBase
{
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<SpriteRenderer>().sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "tree" + Random.Range(3, 5));
    }

}
