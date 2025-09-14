using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 左ボタン3D : MonoBehaviour
{
    public GameObject Reciever;
    public int K;

    void Update()
    {

        if (Input.GetMouseButtonDown(0) && K == 1) // 右キーが押されたら
        {
            Debug.Log(2);

                

            

        }
        K = 0;
    }
    void OnMouseOver()
    {
        Debug.Log(1);
        K = 1;

    }



}
