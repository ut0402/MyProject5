using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class 右ボタン3D : MonoBehaviour
{
    public GameObject Reciever;
    public int K;
    public int v;

    void Update()
    {

        if (Input.GetMouseButtonDown(0)) // 右キーが押されたら
        {
            Debug.Log("bb");
            if (K == 1)
            {
                Debug.Log("cc");
                Reciever.gameObject.SendMessage("右ボタン3d");
            }
            
        }
        K = 0;
    }
    void OnMouseOver()
    {
        Debug.Log("aa");
        K = 1;

    }
}
