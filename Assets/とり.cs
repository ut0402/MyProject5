using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class とり : MonoBehaviour
{
    SpriteRenderer spriteRendrer;
    public Sprite[] costume = new Sprite[1];

    private float waitTime = 0.5f; // 2秒待つ
    private float timer = 0f;
    private bool isWaiting = true;


    public int seigyocos;

    // Start is called before the first frame update
    void Start()
    {
        spriteRendrer = this.gameObject.GetComponent<UnityEngine.SpriteRenderer>();
        this.transform.position = new Vector3(11f, 3, -1);
        spriteRendrer.sprite = costume[1];
        spriteRendrer.flipX = true;
        seigyocos = 1;

        

    }

    // Update is called once per frame
    void FixedUpdate()
    {


        

        if (isWaiting)
        {
            

            timer += Time.deltaTime; // 経過時間を加算

            if (timer >= waitTime)
            {
                

                if (seigyocos == 1)
                {
                    spriteRendrer.sprite = costume[0];
                    seigyocos = 0;
                }
                else 
                {
                    spriteRendrer.sprite = costume[1];
                    seigyocos = 1;
                }

                
                timer =0f;
            } 

        }

            if (transform.position.x > -12)
        {
            transform.position -= new Vector3(0.05f, 0, 0);
        }

        if (transform.position.x < -12)
        {
            this.gameObject.SetActive(false);
            this.transform.position = new Vector3(11f, Random.Range(1,5), -1);
            this.gameObject.SetActive(true);
        }


    }
    
}
