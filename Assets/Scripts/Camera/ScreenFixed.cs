using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenFixed : MonoBehaviour
{
    // fix�ϰ� ���� �ػ�
    public int setWidth = 1920;
    public int setHeight = 1080;

    //����� �ػ� üũ
    public float deviceWidth;
    public float deviceHeight;
    private void Awake()
    {
        deviceWidth = Screen.width;
        deviceHeight = Screen.height;
    }

    void Start()
    {
        ConfigureFullScreenViewport();
    }

    void ConfigureFullScreenViewport()
    {
        Screen.fullScreen = true;
        GetComponent<Camera>().rect = new Rect(0, 0, 1, 1);
    }
}
