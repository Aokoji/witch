using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera_Follow : MonoBehaviour
{

    public float movieSpeed;
    public GameObject targetPoint;  //跟踪目标
    public Camera followUI;
    public static float pixelToUnit = 80f;
    public static float cameraScale = 1;
    public static float widthScale = 1;
    //默认分辨率
    public Vector2 resolution;

    private void Awake()
    {
        resolution = new Vector2(1660, 1080);
        var camera = GetComponent<Camera>();
        if (camera.orthographic)     //正交摄像机
        {
            widthScale = Screen.width / resolution.x;
            cameraScale = Screen.height / resolution.y;
            pixelToUnit = 80 * cameraScale;
            camera.orthographicSize = Screen.height / 2 / pixelToUnit;        //相机比例恒为
            followUI.orthographicSize = camera.orthographicSize;
        }
    }

    void Start()
    {
        movieSpeed = 1.5f;
    }

    // Update is called once per frame
    void Update()
    {
        movieFollow();

    }

    private void movieFollow()
    {
        if (targetPoint != null)
        {
            transform.position += new Vector3(targetPoint.transform.position.x - transform.position.x + targetPoint.transform.forward.x * 2,
                                 targetPoint.transform.position.y - transform.position.y + Vector2.up.y * 3) * movieSpeed * Time.deltaTime;
        }
    }
}
