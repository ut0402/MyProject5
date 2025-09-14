using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class みらいーな3D : MonoBehaviour
{

    public static int 場所変数;
    public static int 場所変数2;
    public int 加算;
    public static float スピード;
    public static float Zポジ;



    void Start()
    {
        this.transform.position = new Vector3(0, 6.13f, -115.82f);
        場所変数 = 2;
        場所変数2 = 0;
        スピード = 1f;
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        this.transform.position += new Vector3(0f, 0f, スピード);
        Zポジ = this.transform.position.z;
        スピード += 0.0018f;



    }

    void 上ボタン3d()
    {
        if (this.transform.position.y < 30)
        {
            transform.position += new Vector3(0f, 10, 0);
            右手.上 = 1;
        }

    }
    void 右ボタン3d()
    {
        if (場所変数 != 3)
        {
            場所変数 += 1;
            transform.position += new Vector3(20f, 0, 0);

        }

    }

    void 左ボタン3d()
    {
        if (場所変数 != 1)
        {
            場所変数 -= 1;
            transform.position -= new Vector3(20f, 0, 0);

        }

    }



    void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.name == "サボテン1(Clone)" || other.gameObject.name == "サボテン2(Clone)" || other.gameObject.name == "サボテン3(Clone)" || other.gameObject.name == "とり(Clone)")
        {
            SceneManager.LoadScene("3Dゲームオーバーシーン");
        }

    }
}
