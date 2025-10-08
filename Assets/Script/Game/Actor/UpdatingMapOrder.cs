using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;

public class UpdatingMapOrder : MonoBehaviour
{
    // Start is called before the first frame update

    public SpriteRenderer orderSprite;
    public Transform targetOrder;
    public bool isplayer;
    public SortingGroup group;
    void Start()
    {
        if(orderSprite == null)
            orderSprite = GetComponent<SpriteRenderer>();
        if(targetOrder == null)
            targetOrder = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isplayer)
            group.sortingOrder = -(int)(targetOrder.position.y * 100);
        else
            orderSprite.sortingOrder = -(int)(targetOrder.position.y * 100);
    }
}
