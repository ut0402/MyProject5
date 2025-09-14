using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class サボテン3 : MonoBehaviour
{ 
private float waitTime3 = 9f; // 6秒待つ
private float timer3 = 0f;
private int isWaiting3 = 0;
// Start is called before the first frame update
void Start()
{

    this.transform.position = new Vector3(12f, -3, -1);

}

// Update is called once per frame
void FixedUpdate()
{

    if (isWaiting3 == 0)
    {

        timer3 += Time.deltaTime; // 経過時間を加算

        if (timer3 >= waitTime3)
        {
            isWaiting3 = 1; // 待ち時間が終了
        }

        this.transform.position = new Vector3(12f, -3, -1);
    }



    if (isWaiting3 == 1)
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
            isWaiting3 = 0;
        }

    }

}
}