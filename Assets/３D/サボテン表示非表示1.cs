using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class サボテン表示非表示1 : MonoBehaviour
{

    public GameObject サボテン1;
    public GameObject サボテン2;
    public GameObject サボテン3;

    public GameObject 鳥;

    public float ランダム;
    public int ランダム2;
    public int ロック;
    public static int 鳥ON;

    IEnumerator waitsabo()
    {
        ランダム = Random.Range(0.6f, 1f);
        yield return new WaitForSeconds(ランダム);
        ロック = 0;
    }
    void Start()
    {
        鳥ON = 0;

    }

    // Update is called once per frame
    void FixedUpdate()
    {

        ランダム2 = Random.Range(0, 3);


        if (鳥ON == 0)
        {
            鳥ON = 1;
            鳥.gameObject.SetActive(true);
            Instantiate(鳥);
        }


        if  (ランダム2 == 0 && ロック == 0)
        {
            ロック = 1;
            サボテン1.gameObject.SetActive(true);
            Instantiate(サボテン1);
            StartCoroutine("waitsabo");
        }
        else
        {
            if (ランダム2 == 1 && ロック == 0)
            {
                ロック = 1;
                サボテン2.gameObject.SetActive(true);
                Instantiate(サボテン2);
                StartCoroutine("waitsabo");
            }
            else
            {
                if (ランダム2 == 2 && ロック == 0)
                {
                    ロック = 1;
                    サボテン3.gameObject.SetActive(true);
                    Instantiate(サボテン3);
                    StartCoroutine("waitsabo");

                }

            }

        }

        
        
        


    }
}
