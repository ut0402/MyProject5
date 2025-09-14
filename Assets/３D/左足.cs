using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 左足 : MonoBehaviour
{
    public int ロック;
    public static int 上;
    public int 向き;


    IEnumerator jamp右手()
    {

        this.transform.eulerAngles = new Vector3(14.237f, 20.594f, -175.451f);
        yield return new WaitForSeconds(2f);
        this.transform.eulerAngles = new Vector3(19.612f, 15.586f, -192.519f);
        ロック = 0;
        上 = 0;
    }

    void Start()
    {
        this.transform.eulerAngles = new Vector3(19.612f, 15.586f, -192.519f);
        上 = 0;
        向き = 1;
    }

    // Update is called once per frame
    void FixedUpdate()
    {


        if (ロック == 0 && 上 == 0) // 360度系を考慮
        {
            this.transform.eulerAngles = new Vector3(-1 * 右足.右足変数, 15.586f, -192.519f);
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
