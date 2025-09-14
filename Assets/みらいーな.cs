using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class みらいーな : MonoBehaviour
{

    SpriteRenderer spriteRendrer;
    public Sprite[] costume = new Sprite[1];

    IEnumerator wait()
    {
        yield return new WaitForSeconds(2f);
        spriteRendrer.sprite = costume[1];
    }

    private void Start()
    {
        spriteRendrer = this.gameObject.GetComponent<UnityEngine.SpriteRenderer>();
    }

    private void FixedUpdate()
    {




        if (transform.position.y > -3)
        {
            transform.position -= new Vector3(0, 0.04f, 0);
        }

    }

    private void うえボタンジャンプしろ()
    {
        if(transform.position.y <= 4)
        {
            transform.position += new Vector3(0, 1f, 0);
            spriteRendrer.sprite = costume[0];
            StartCoroutine("wait");
        }

    }

    private void みぎボタンまえにすすめ()
    {//Message1を受け取った時
        transform.position += new Vector3(0.5f, 0, 0);
    }

    private void ひだりボタンうしろにもどれ()
    {//Message1を受け取った時
        if (transform.position.x > -10)
        {
            transform.position += new Vector3(-0.5f, 0, 0);
        }
            
    }


    void OnTriggerEnter(Collider other)
    {

        Debug.Log(1);
        if (other.gameObject.name == "000_sabo1")
        {
            SceneManager.LoadScene("ゲームオーバーシーン");
        }
        if (other.gameObject.name == "とり")
        {
            SceneManager.LoadScene("ゲームオーバーシーン");
        }
        if (other.gameObject.name == "000_sabo2")
        {
            SceneManager.LoadScene("ゲームオーバーシーン");
        }
        if (other.gameObject.name == "000_sabo3")
        {
            SceneManager.LoadScene("ゲームオーバーシーン");
        }
    }

}
