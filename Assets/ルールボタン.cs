using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ルールボタン : MonoBehaviour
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
            if (transform.position.x < 20)
            {
                this.transform.Translate(0.01f * kasoku, 0, 0);
                kasoku += 1;
            }
        }

        if (transform.position.x > 14)
        {

                SceneManager.LoadScene("ルールシーン");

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
