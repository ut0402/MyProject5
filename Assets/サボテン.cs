using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class サボテン : MonoBehaviour
{
    private float waitTime1 = 2f; // 2秒待つ
    private float timer1 = 0f;
    private int isWaiting1 = 0;
    // Start is called before the first frame update
    void Start()
    {
        
        this.transform.position = new Vector3(12f, -3, -1);

    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if (isWaiting1 == 0)
        {

            timer1 += Time.deltaTime; // 経過時間を加算

            if (timer1 >= waitTime1)
            {
                isWaiting1 = 1; // 待ち時間が終了
            }

            this.transform.position = new Vector3(12f, -3, -1);
            
        }



        if (isWaiting1 == 1)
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
                isWaiting1 = 0;
            }

        }
           
    }
}
