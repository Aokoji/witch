using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//渐变过度窗口
public class FadePanel : MonoBehaviour
{
    public Text middleText;
    //播放位置在中间，改过的
    public void showFadeIn(Action callback,int fade)
    {
        middleText.gameObject.SetActive(false);
        AnimationTool.playAnimator2(gameObject, ((fadeType)fade).ToString(), () =>
        {
            gameObject.SetActive(false);
            callback?.Invoke();
        });
    }

    public void showBlackFade(string context,float waittime,Action callLoad,Action callBack)
    {
        middleText.text = TranslateConfig.getTranslate(context);
        AnimationTool.playAnimator2(gameObject, fadeType.BlackIn.ToString(), () =>
        {
            callLoad?.Invoke();
        });
        RunSingel.Instance.laterDo(waittime, () =>
        {
            middleText.gameObject.SetActive(false);
            AnimationTool.playAnimator2(gameObject, fadeType.BlackOut.ToString(), () =>
            {
                callBack?.Invoke();
                gameObject.SetActive(false);
            });
        });
    }

    enum fadeType
    {
        FadeType1=1,
        FadeType2=2,
        BlackIn,
        BlackOut,
    }
}
