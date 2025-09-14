using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class time : MonoBehaviour
{
    public int タイマー;

    IEnumerator タイマー開始()
    {
        while(タイマー != 0)
        {
            yield return new WaitForSeconds(1f);
            タイマー -= 1;
            gameObject.GetComponent<UnityEngine.UI.Text>().text = タイマー.ToString();
        }

        SceneManager.LoadScene("3Dゲームクリアシーン");

    }

        void Start()
    {
        タイマー = 20;
        gameObject.GetComponent<UnityEngine.UI.Text>().text = "20";
        StartCoroutine("タイマー開始");
    }

}
