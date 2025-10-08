using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class WorldLight : MonoBehaviour
{       //变化色
    public Gradient todusk;
    public Gradient tonight;
    public Gradient tolate;

    public UnityEngine.Rendering.Universal.Light2D light;
    private void Start()
    {
        gap = 0;
    }
    float gap;
    float sum = 5;  //5秒完成转换
    public void setmorning()
    {
        light.color = Color.white;
    }
    public void setdusk()
    {
        RunSingel.Instance.runTimer(settimeColor(todusk));
    }
    public void setnight()
    {
        RunSingel.Instance.runTimer(settimeColor(tonight));
    }
    public void setlate()
    {
        RunSingel.Instance.runTimer(settimeColor(tolate));
    }
    IEnumerator settimeColor(Gradient line)
    {
        while (true)
        {
            yield return new WaitForSeconds(0.1f);
            gap += 0.1f;
            if (gap >= sum)
            {
                gap = 0;
                break;
            }
            else
                light.color = line.Evaluate(gap / sum);
        }
    }
}
