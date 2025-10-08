using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AutoTransText : MonoBehaviour
{
    void Start()
    {
        var node = GetComponent<Text>();
        if (node != null)
            node.text = TranslateConfig.getTranslate(node.text);
    }

}
