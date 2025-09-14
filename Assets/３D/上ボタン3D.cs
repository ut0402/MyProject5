using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 上ボタン3d : MonoBehaviour
{
    public GameObject Reciever;
    public AudioClip sound1;
    AudioSource audioSource;
    public int 音1 = 0;



    void Start()
    {

        audioSource = GetComponent<AudioSource>();

    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            
            音1 = 1;
            Reciever.gameObject.SendMessage("うえボタン3d");
            右手.上 = 1;
            audioSource.Play();
            audioSource.PlayOneShot(sound1);
        }
    }
    }
