using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class みらいーなゲームクリア : MonoBehaviour
{
    private float waitTime = 0.1f; // 2秒待つ
    private float timer = 0f;
    private int isWaiting = 1;

    public int i = 0;
    // Start is called before the first frame update
    void Start()
    {
        this.transform.position = new Vector3(-11.89f, -1.58f, -1);
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if (this.transform.position.x > 12)
        {
            isWaiting = 3;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        if (isWaiting == 1)
        {
            timer += Time.deltaTime; // 経過時間を加算
            if (timer >= waitTime)
            {

                this.transform.position += new Vector3(0.1f, -0.05f, 0);
                i += 1;

                if (i > 30)
                {

                    isWaiting = 2;
                    timer = 0f;
                    i = 0;
                }
            }

        }

        if (isWaiting == 2)
        {
            timer += Time.deltaTime; // 経過時間を加算

            if (timer >= waitTime)
            {

                this.transform.position += new Vector3(0.1f, 0.05f, 0);
                i += 1;

                if (i > 30)
                {

                    isWaiting = 1;
                    timer = 0f;
                    i = 0;
                }
            }


        }
    }
}
