using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class みらいーな3D2 : MonoBehaviour
{

    public static int 場所変数;
    public GameObject Reciever;
    public AudioClip sound1;
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    void Update()
    {
        Vector3 screenPosition = Input.mousePosition;
        screenPosition.z = 10.0f; // 必要に応じてカメラからの距離を指定
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);


        if (Input.GetMouseButtonDown(0)) // 右キーが押されたら
        {

            if (worldPosition.x > -6.15f && worldPosition.x < -2.9f && worldPosition.y > 26.6f && worldPosition.y < 27.6f)
            {
                Reciever.gameObject.SendMessage("左ボタン3d");
            }

            if (worldPosition.x < 6.16f && worldPosition.x > 2.78f && worldPosition.y > 26.6f && worldPosition.y < 27.6f)
            {
                Reciever.gameObject.SendMessage("右ボタン3d");
            }

            if (worldPosition.x < 0.87f && worldPosition.x > -0.87f && worldPosition.y < 28.3f && worldPosition.y > 26.5f)
            {
                Reciever.gameObject.SendMessage("上ボタン3d");
                audioSource.PlayOneShot(sound1);
            }

            if (worldPosition.x < 7.9f && worldPosition.x > 6.5f && worldPosition.y < 34.2f && worldPosition.y > 33f)
            {
                SceneManager.LoadScene("スタートシーン");
            }

            //Debug.Log($"X座標: {worldPosition.x}, Y座標: {worldPosition.y}");

        }
    }

}
