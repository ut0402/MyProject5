using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class 制御 : MonoBehaviour
{
    private float waitTime4 = 20f; // 6秒待つ
    private float timer4 = 0f;
    private int isWaiting4 = 0;

    private int goal = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isWaiting4 == 0)
        {

            timer4 += Time.deltaTime; // 経過時間を加算
            
            if (timer4 >= waitTime4)
            {
                isWaiting4 = 1; // 待ち時間が終了
                goal += 20;
                

            }



        }

        if (goal == 20)
        {
            SceneManager.LoadScene("ゲームクリアシーン");

        }
    }
}
