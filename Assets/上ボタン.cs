using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class 上ボタン : MonoBehaviour
{

    public GameObject Reciever;
    public AudioClip sound1;
    AudioSource audioSource;
    public int 音1 = 0;


    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

        if (音1 == 1) 
        {
            //audioSource.PlayOneShot(sound1);
            音1 = 0;
        }

    }

    void OnMouseOver() 
    {
        if (Input.GetMouseButtonDown(0))
        {
            //audioSource.PlayOneShot(sound1);
            audioSource.PlayOneShot(sound1);
            音1 = 1;
            Reciever.gameObject.SendMessage("うえボタンジャンプしろ");

        }

    }


}
