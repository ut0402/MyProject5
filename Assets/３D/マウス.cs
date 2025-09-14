using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class マウス : MonoBehaviour
{

    public static float mouseX;
    public static float mouseY;

    // Update is called once per frame
    void Update()
    {
        //Vector3 mousePosition = Input.mousePosition;
        //mouseX = mousePosition.x;
        //mouseY = mousePosition.y;

        Touch touch = Input.GetTouch(0);

        // スクリーン座標を取得
        Vector3 screenPosition = new Vector3(touch.position.x, touch.position.y, Camera.main.nearClipPlane);

        // ワールド座標に変換
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        mouseX = touch.position.x;
        mouseY = touch.position.y;

    }


}
