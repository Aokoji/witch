using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using customEvent;

public class Main : MonoBehaviour
{
    public bool isClearData;
    public enum S_SaverNames
    {
        WitchsAtelier,
        CustomAtelier,  //player save
    }
    void Start()
    {
#if UNITY_EDITOR
        if (isClearData)
            File.Delete(Application.persistentDataPath + "/" + S_SaverNames.WitchsAtelier.ToString());
#endif
        GameManager.Instance.initManager();
        TableManager.Instance.init();
    }

    private void Update()
    {
        EventAction.Instance.TriggerAction(eventType.mainUpdate);
    }
}
