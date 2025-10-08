using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;

public class view_cameraA : CameraBase
{
    public static float cameraScale = 1;
    public const float movieSpeed = 2f;  //相机跟随移动速度

    private void Start()
    {
        EventAction.Instance.AddEventGather<int,int>(eventType.changeMap_II, setMapSquare);
    }
    public override void initCameraA(Transform target)
    {
        base.initCameraA(target);
        targetPoint = target;
        transform.localPosition = new Vector3(target.transform.localPosition.x, target.transform.localPosition.y, -10);
    }
    public void setMapSquare(int a,int b)
    {
        var map = MapManager.Instance.getCurMap();
        camAndMapgap.x = map.basePoint.y + (map.mPaddingT - camFarm.y / 2);//上
        camAndMapgap.y = map.basePoint.y - (map.mPaddingB - camFarm.y / 2);//下
        camAndMapgap.z = map.basePoint.x + (map.mPaddingR - camFarm.x / 2);//右
        camAndMapgap.w = map.basePoint.x - (map.mPaddingL - camFarm.x / 2);//左
    }
    private void LateUpdate()
    {
        //movieFollow();
        movieOnActor();
    }
    Vector3 movelength; //内部常用变量
    Vector3 stayvec = new Vector3(0, 0, -10);   //相机拉距常量

    Vector2 camFarm = new Vector2(25f, 14);       //测试量  相机视野范围    size 6
    Vector4 camAndMapgap=Vector4.zero; //地图视距边界

    float movespeed = 1.5f;

    //相机锁定跟随
    private void movieOnActor()
    {
        if (actCallback!=null)
        {
            if(curTargetVec != Vector3.zero)
            {
                if (Vector3.Distance(transform.position, curTargetVec) < 0.1f)
                {
                    RunSingel.Instance.laterDo(0.5f, () =>
                    {
                        actCallback?.Invoke();
                    });
                    curTargetVec = Vector3.zero;
                    return;
                }
                transform.Translate((curTargetVec - transform.position).normalized * Time.fixedDeltaTime * movespeed);
            }
        }
        else if (targetPoint != null)
        {
            movelength = targetPoint.transform.position + stayvec;
            //进行边缘检测
            //不考虑地图小情况
            if (movelength.x > camAndMapgap.z)
                movelength.x = camAndMapgap.z;
            if (movelength.x < camAndMapgap.w)
                movelength.x = camAndMapgap.w;
            if (movelength.y > camAndMapgap.x)
                movelength.y = camAndMapgap.x;
            if (movelength.y < camAndMapgap.y)
                movelength.y = camAndMapgap.y;

            transform.position = movelength;
        }
    }

    //相机平滑跟随
    private void movieFollow()
    {
        if (targetPoint != null)
        {
            movelength = new Vector3(targetPoint.transform.position.x - transform.position.x + targetPoint.transform.localScale.x * 2,
                                 targetPoint.transform.position.y - transform.position.y + Vector2.up.y * 3f) * movieSpeed * Time.deltaTime;              //加y轴的跟随
            //movelength = new Vector3(targetPoint.transform.position.x - transform.position.x + targetPoint.transform.localScale.x * 2, 0, 0) * movieSpeed * Time.deltaTime;
            transform.position += movelength;
            //moveBG();
        }
    }

    //获得相机到目标的向量（工具
    public override Vector3 getToTargetVec()
    {
        if (targetPoint == null)
            return base.getToTargetVec();
        else
        {
            Vector3 vec = transform.position - targetPoint.transform.position;
            vec.z = 0;
            return vec;
        }
    }

    /*
    public void moveBG()
    {
        speed = Vector2.right * movelength.x * bg1MoveSpeed;
        offset1 += speed * Time.deltaTime;
        mat1.SetTextureOffset("_MainTex", offset1);//大背景图像位移
        //speed = Vector2.right * movelength.x * bg2MoveSpeed;
        //offset2 += speed * Time.deltaTime;
        //mat2.SetTextureOffset("_MainTex", offset2);//大背景图像位移
    }
    */
}
