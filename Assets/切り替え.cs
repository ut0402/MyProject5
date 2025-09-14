using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class 切り替え : MonoBehaviour
{

    public static int ver;
    public static int 初期;
    public AudioClip sound1;
    AudioSource audioSource;

    public int みらいーなB;
    public int みらいーなA;

    SpriteRenderer spriteRendrer;
    public Sprite[] costume = new Sprite[2];


    IEnumerator 再生()
    {

        yield return new WaitForSeconds(0.5f);


        初期 = 1;
        if (ver == 2)
        {

            ver = 3;
            spriteRendrer.sprite = costume[1];
            SceneManager.LoadScene("3Dスタートシーン");
        }
        else
        {
            ver = 2;
            spriteRendrer.sprite = costume[0];
            SceneManager.LoadScene("スタートシーン");
        }


    }

    void Start()
    {
        spriteRendrer = this.gameObject.GetComponent<UnityEngine.SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();


        if (初期 == 0)
        {
            ver = 2;
            spriteRendrer.sprite = costume[0];
        }

        if (ver == 2)
        {

            spriteRendrer.sprite = costume[0];
        }
        else
        {
            spriteRendrer.sprite = costume[1];
        }


        


    }

    void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            audioSource.PlayOneShot(sound1);
            StartCoroutine("再生");
        }

    }

    void 上ボタンジャンプしろ()
    {
        spriteRendrer.sprite = costume[みらいーなB];
        StartCoroutine("着地");
        spriteRendrer.sprite = costume[みらいーなA];
    }



}
