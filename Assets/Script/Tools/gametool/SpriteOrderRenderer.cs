using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteOrderRenderer : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var layer = GetComponentInParent<SpriteRenderer>().sortingOrder;
        GetComponent<SpriteRenderer>().sortingOrder = layer;
    }
}
