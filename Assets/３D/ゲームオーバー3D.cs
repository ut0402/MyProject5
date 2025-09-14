using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ゲームオーバー3D : MonoBehaviour
{
    public int y座標k;
    public float y座標;

    IEnumerator 開始()
    {
        while (this.transform.position.x > -60)
        {
            y座標k = 0;
            y座標 = 0.3f;
            while (y座標k != 15)
            {
                this.transform.position += new Vector3(-0.6f, y座標, 0f);
                this.transform.rotation *= Quaternion.Euler(1, -1, 3f);
                yield return new WaitForSeconds(0.01f);
                y座標k += 1;
            }

            y座標 = -0.3f;
            while (y座標k != 0)
            {
                this.transform.position += new Vector3(-0.6f, y座標, 0f);
                this.transform.rotation *= Quaternion.Euler(1, -1, 3f);
                yield return new WaitForSeconds(0.01f);
                y座標k -= 1;
            }






        }



    }


    void Start()
    {
        this.transform.position = new Vector3(56f, 12.2f, 315.3f);
        this.transform.rotation = Quaternion.Euler(0, -50, 0);
        StartCoroutine("開始");
    }
}
