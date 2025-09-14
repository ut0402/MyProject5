using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class サボテン3動き : MonoBehaviour
{
    public int ロック;
    public static int 上;
    public int 向き;
    public int 変数;
    public int Z軸;
    public int X場所;
    public int X場所r;
    public int キー;


    void Start()
    {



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

        変数 = -90;
        this.transform.eulerAngles = new Vector3(0, 90f, 0);
        this.transform.position = new Vector3(X場所, 2.8f, -731f);

        Z軸 = 0;
        上 = 0;
        向き = 1;

        this.transform.position = new Vector3(X場所, 2.8f, みらいーな3D.Zポジ + 265);
        this.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if (キー == 0)
        {
            キー = 1;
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
                    if (X場所r == 3)
                    {
                        X場所 = 21;
                    }
                }
            }

            this.transform.position = new Vector3(X場所, 2.8f, みらいーな3D.Zポジ + 265);

        }

        if (this.transform.position.z < みらいーな3D.Zポジ - 10)
        {

            Destroy(gameObject);
        }
    }

}


