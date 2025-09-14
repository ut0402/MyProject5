using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class 制御旗 : MonoBehaviour
{



    void Start()
    {

    }
    void Update()
    {
        Vector3 screenPosition = Input.mousePosition;
        screenPosition.z = 10f; // 必要に応じてカメラからの距離を指定
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);


        if (Input.GetMouseButtonDown(0)) // 右キーが押されたら
        {

            if (worldPosition.x < -6.5f && worldPosition.x > -7.9f && worldPosition.y < 30f && worldPosition.y > 28f)
            {
                SceneManager.LoadScene("スタートシーン");
            }

            

        }
    }

}
