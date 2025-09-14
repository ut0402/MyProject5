using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 左手 : MonoBehaviour
{

    public int ロック;
    public static int 上;
    public int 向き;

    

    IEnumerator jamp右手()
    {

        this.transform.eulerAngles = new Vector3(3.638f, 0.964f, -159f);
        yield return new WaitForSeconds(2f);
        this.transform.eulerAngles = new Vector3(3.61f, -1.063f, -121.485f);
        ロック = 0;
        上 = 0;
    }

    void Start()
    {
        this.transform.eulerAngles = new Vector3(3.61f, -1.063f, -121.485f);
        上 = 0;
        向き = 1;
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if (ロック == 0 && 上 == 0) // 360度系を考慮
        {
            this.transform.eulerAngles = new Vector3(3.61f, 右手.右手変数, -121.485f);
        }


        if (上 == 1) // 360度系を考慮
        {
            上 = 2;
            ロック = 1;


            StartCoroutine("jamp右手");
        }


    }

}
