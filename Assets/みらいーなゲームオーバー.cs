using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class みらいーなゲームオーバー : MonoBehaviour
{
    private float waitTime = 0.1f; // 2秒待つ
    private float timer = 0f;
    private int isWaiting = 1;
    private int cos = 0;

    SpriteRenderer spriteRendrer;
    public Sprite[] costume = new Sprite[2];
    public int i = 0;

    void Start()
    {
        spriteRendrer = this.gameObject.GetComponent<UnityEngine.SpriteRenderer>();
        cos = 0;

    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if (this.transform.position.x > 0)
        {
            isWaiting = 3;
            spriteRendrer.sprite = costume[cos];
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        if (isWaiting == 1)
        {
            timer += Time.deltaTime; // 経過時間を加算
            if (timer >= waitTime)
            {
                transform.rotation = Quaternion.Euler(0, 0, 20);
                this.transform.position += new Vector3(0.2f, -0.05f, 0);
                spriteRendrer.sprite = costume[cos];
                i += 1;

                  if(cos == 2)
                  {
                    cos = 0;
                  }
                  else
                  {
                    cos += 1;
                  }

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
                transform.rotation = Quaternion.Euler(0, 0, 20);
                this.transform.position += new Vector3(0.2f, 0.05f, 0);
                i += 1;

                if (cos == 2)
                {
                    cos = 0;
                }
                else
                {
                    cos += 1;
                }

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
