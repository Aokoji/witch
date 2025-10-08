using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class testEnemyKeyBoard : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            GetComponent<N_MapBornPos>().createFirstEnemyTest();
        }
    }
}
