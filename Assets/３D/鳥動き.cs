using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 鳥動き : MonoBehaviour
{
    public int ロック;
    public static int 上;
    public int 向き;
    public int 変数;
    public float Z軸;
    public int X場所;
    public int X場所r;

    IEnumerator tori()
    {

        while (this.transform.position.z > Z更新.Zポジ - 10)
        {
            Z軸 -= 1;
            this.transform.position = new Vector3(X場所, 18.75f, Z軸);
            yield return new WaitForSeconds(0.1f);

            if(this.transform.position.z - Z更新.Zポジ > 300)
            {
                Z軸 = Z更新.Zポジ + 265;
            }
        }

        サボテン表示非表示1.鳥ON = 0;
        Destroy(gameObject);

    }

    void Start()
    {
        this.transform.position = new Vector3(X場所, 18.75f, Z更新.Zポジ + 265);
        X場所r = Random.Range(1, 4);

        if (X場所r == 1)
        {
            X場所 = -18;
        }
        else
        {
            if (X場所r == 2)
            {
                X場所 = 0;
            }
            else
            {
                X場所 = 21;
            }
        }

        this.transform.eulerAngles = new Vector3(0, -90f, 0);
        //this.transform.position = new Vector3(X場所, 18.75f, 265);

        Z軸 = Z更新.Zポジ　+ 265;
        上 = 0;
        向き = 1;

        StartCoroutine("tori");

    }

}
