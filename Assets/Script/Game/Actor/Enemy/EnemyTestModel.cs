using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class EnemyTestModel : EnemyBase
{
    // Start is called before the first frame update
    public void initData()
    {
        line.setlength(1);
        line.gameObject.SetActive(false);
        curhp = maxhp;
    }
    public int maxhp;

    public override void behit(int num, Vector3 from, int power = 0, bool isplayer = true)
    {
        line.gameObject.SetActive(true);
        line.setlength(Mathf.Max(0, (float)curhp / maxhp));
        AnimationTool.playAnimator(body, "normalenemy_behit", false, () =>
        {
            AnimationTool.playAnimator(body, "slime_idle");
        });

    }
}
