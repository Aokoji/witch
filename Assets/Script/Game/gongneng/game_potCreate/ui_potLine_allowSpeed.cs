using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//炼金控制进度  速度的指示箭头   》》》
public class ui_potLine_allowSpeed : UIBase
{
    public GameObject allow1;
    public GameObject allow2;
    public GameObject allow3;

    float gaplow1=-0.1f;
    float gaplow2=-0.25f;
    float gaphigh1=0.1f;
    float gaphigh2=0.25f;
    public void setData(float speednum)
    {
        allow1.SetActive(false);
        allow2.SetActive(false);
        allow3.SetActive(false);
        if (speednum < 0)
        {
            allow1.transform.localScale = new Vector3(-1, 1, 1);
            allow1.SetActive(true);
            if (speednum <= gaplow1)
            {
                allow2.transform.localScale = new Vector3(-1, 1, 1);
                allow2.SetActive(true);
            }
            if (speednum <= gaplow2)
            {
                allow3.transform.localScale = new Vector3(-1, 1, 1);
                allow3.SetActive(true);
            }
        }
        else if (speednum > 0)
        {
            allow1.transform.localScale = Vector3.one;
            allow1.SetActive(true);
            if (speednum >= gaphigh1)
            {
                allow2.transform.localScale = Vector3.one;
                allow2.SetActive(true);
            }
            if (speednum >= gaphigh2)
            {
                allow3.transform.localScale = Vector3.one;
                allow3.SetActive(true);
            }
        }
    }
}
