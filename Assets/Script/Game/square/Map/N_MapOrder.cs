using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class N_MapOrder : MonoBehaviour
{
    //参考target的position来选择层级
    public Transform targetObj;
    private void Start()
    {
        GetComponent<SpriteRenderer>().sortingOrder = -(int)(targetObj == null ? transform.position.y * 100 : targetObj.position.y * 100);
    }
}
