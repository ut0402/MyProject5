using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using UnityEngine;
using UnityEngine.SceneManagement;

public class スタートボタン : MonoBehaviour
{
    int bottan = 0;
    int kasoku = 1;


    void Start()
    {
        bottan = 0;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (bottan == 1)
        {
            if (transform.position.x < 14)
            {
                this.transform.Translate(0.01f * kasoku, 0, 0);
                kasoku += 1;
            }
        }

        if (transform.position.x > 14)
        {
            if(切り替え.ver == 2)
            {
                切り替え.初期 = 0;
                SceneManager.LoadScene("ゲームシーン");
            }
            else
            {
                切り替え.初期 = 0;
                SceneManager.LoadScene("3Dゲームシーン");
            }
            
        }


    }
    void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0) && bottan == 0)
        {
            bottan = 1;

        }

    }
}
