using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class サボテン2 : MonoBehaviour
{
    private float waitTime2 = 6f; // 6秒待つ
    private float timer2 = 0f;
    private int isWaiting2 = 0;
    // Start is called before the first frame update
    void Start()
    {

        this.transform.position = new Vector3(12f, -3, -1);

    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if (isWaiting2 == 0)
        {

            timer2 += Time.deltaTime; // 経過時間を加算

            if (timer2 >= waitTime2)
            {
                isWaiting2 = 1; // 待ち時間が終了
            }

            this.transform.position = new Vector3(12f, -3, -1);

        }



        if (isWaiting2 == 1)
        {
            if (transform.position.x > -12)
            {
                transform.position -= new Vector3(0.05f, 0, 0);
            }

            if (transform.position.x < -12)
            {
                this.gameObject.SetActive(false);
                this.transform.position = new Vector3(11f, -3, -1);
                this.gameObject.SetActive(true);
                isWaiting2 = 0;
            }

        }

    }
}
