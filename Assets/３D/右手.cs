using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 右手 : MonoBehaviour
{
    public static int 右手変数;
    public int ロック;
    public static int 上;
    public int 向き;

    IEnumerator wait右手()
    {

        if (上 == 0 && 向き == 1) // 360度系を考慮
        {

            右手変数 -= 2;
            this.transform.eulerAngles = new Vector3(3.61f, 右手変数, -60.697f);
            yield return new WaitForSeconds(0f);
            if (右手変数 < -30)
            {
                向き = 2;
            }
            
        }

        if (上 == 0 && 向き == 2) // 360度系を考慮
        {

            右手変数 += 2;
            this.transform.eulerAngles = new Vector3(3.61f, 右手変数, -60.697f);
            yield return new WaitForSeconds(0f);
            if (右手変数 > 30)
            {
                向き = 1;
            }

        }
        ロック = 0;

    }

    IEnumerator jamp右手()
    {
        
        this.transform.eulerAngles = new Vector3(3.638f, 0.964f, -20.429f);
        yield return new WaitForSeconds(2f);
        this.transform.eulerAngles = new Vector3(3.61f, 0f, -60.697f);
        ロック = 0;
        上 = 0;
    }

    void Start()
    {
        this.transform.eulerAngles = new Vector3(3.61f, 0f, -60.697f);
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


            StartCoroutine("jamp右手");
        }


    }

}
