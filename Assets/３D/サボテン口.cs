using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;



public class サボテン口 : MonoBehaviour
{
    public int ロック;
    public static int 上;
    public int 向き;
    public int 変数;
    public int Z軸;
    public float X;
    public float Z;


    IEnumerator sabokuti()
    {


        while (Z < 20)
        {
            Vector3 currentPosition = transform.localPosition;
            Vector3 currentScale = transform.localScale;
            currentScale.x += X;
            currentPosition.x += X / 100;
            transform.localScale = currentScale;
            transform.localPosition = currentPosition;
            yield return new WaitForSeconds(0.03f);
            Z += 1;
        }

        while (Z > 0)
        {
            Vector3 currentPosition = transform.localPosition;
            Vector3 currentScale = transform.localScale;
            currentScale.x -= X;
            currentPosition.x -= X / 100;
            transform.localScale = currentScale;
            transform.localPosition = currentPosition;
            yield return new WaitForSeconds(0.03f);
            Z += -1;
        }


        ロック = 0;
    }

    void Start()
    {
        ロック = 0;
        Z = 0;
        //this.transform.rotation = Quaternion.Euler(1.321f, -39.126f, 1.624f);
    }

    // Update is called once per frame
    void FixedUpdate()
    {


        if (ロック == 0) // 360度系を考慮
        {
            X = 2f;

            ロック = 1;
            StartCoroutine("sabokuti");

        }



    }

}
