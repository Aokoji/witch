using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraBase : MonoBehaviour
{
    public Camera self;
    public virtual void initCamera() { self = GetComponent<Camera>(); }
    public virtual void initCameraA(Transform target) { self = GetComponent<Camera>(); }
    public virtual Vector3 getToTargetVec() { return Vector3.zero; }

    protected Transform targetPoint;

    //相机自定移动操作
    protected Vector3 curTargetVec; //有值为屏蔽target，zero无用        针对maincam
    protected Action actCallback;   //最好必有
    public void setCamFocus(Vector3 aa,Action callback) { curTargetVec = aa;actCallback = callback; }
    public void setCamFocusPlayerBack(Action callback) { curTargetVec = new Vector3(targetPoint.position.x, targetPoint.position.y, -10);actCallback = callback; }
    public void resetCamPlayer() { curTargetVec = Vector3.zero;actCallback = null; }
}
