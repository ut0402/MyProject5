using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class サボテン2左 : MonoBehaviour
{
    public int ロック;
    public static int 上;
    public int 向き;
    public int 変数;
    public int Z軸;
    public float X;
    public float Z;

    IEnumerator sabohidari()
    {


        while (Z < 10)
        {
            Quaternion currentRotation = this.transform.rotation; // 現在の回転を保持
            Vector3 eulerAngles = currentRotation.eulerAngles; // オイラー角に変換

            eulerAngles.x += X; // X軸の回転だけ変更
            this.transform.rotation = Quaternion.Euler(eulerAngles); // クォータニオンに戻してセット
            transform.position += new Vector3(0f, 0.1f, 0f);
            yield return new WaitForSeconds(0.1f);
            Z += 1;
        }

        while (Z > 0)
        {
            Quaternion currentRotation = this.transform.rotation; // 現在の回転を保持
            Vector3 eulerAngles = currentRotation.eulerAngles; // オイラー角に変換

            eulerAngles.x -= X; // X軸の回転だけ変更
            this.transform.rotation = Quaternion.Euler(eulerAngles); // クォータニオンに戻してセット
            transform.position -= new Vector3(0f, 0.1f, 0f);
            yield return new WaitForSeconds(0.1f);
            Z -= 1;
        }


        ロック = 0;
    }

    void Start()
    {
        ロック = 0;
        //this.transform.rotation = Quaternion.Euler(1.321f, -39.126f, 1.624f);
    }

    // Update is called once per frame
    void FixedUpdate()
    {


        if (ロック == 0) // 360度系を考慮
        {
            X = 0.2f;

            ロック = 1;
            StartCoroutine("sabohidari");

        }



    }

}

