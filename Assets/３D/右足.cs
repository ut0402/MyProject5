using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 右足 : MonoBehaviour
{
    public static int 右足変数;
    public int ロック;
    public static int 上;
    public int 向き;

    IEnumerator wait右手()
    {

        if (上 == 0 && 向き == 1) // 360度系を考慮
        {

            右足変数 -= 2;
            this.transform.eulerAngles = new Vector3(右足変数, 15.586f, -130.293f);
            yield return new WaitForSeconds(0f);
            if (右足変数 < -40)
            {
                向き = 2;
            }

        }

        if (上 == 0 && 向き == 2) // 360度系を考慮
        {

            右足変数 += 2;
            this.transform.eulerAngles = new Vector3(右足変数, 15.586f, -130.293f);
            yield return new WaitForSeconds(0f);
            if (右足変数 > 40)
            {
                向き = 1;
            }

        }
        ロック = 0;

    }

    IEnumerator jamp右手()
    {

        this.transform.eulerAngles = new Vector3(8.999f, 12.778f, -164.887f);
        yield return new WaitForSeconds(2f);
        this.transform.eulerAngles = new Vector3(19.612f, 15.586f, -130.293f);
        ロック = 0;
        上 = 0;
    }

    void Start()
    {
        this.transform.eulerAngles = new Vector3(19.612f, 15.586f, -130.293f);
        上 = 0;
        向き = 1;
    }

    // Update is called once per frame
    void FixedUpdate()
    {


        if (ロック == 0 && 上 == 0) // 360度系を考慮
        {

            ロック = 1;
            StartCoroutine("wait右手");
        }

        if (上 == 1) // 360度系を考慮
        {
            上 = 2;
            ロック = 1;
            Debug.Log(上);


            StartCoroutine("jamp右手");
        }


    }

}