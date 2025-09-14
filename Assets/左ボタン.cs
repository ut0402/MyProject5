using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 左ボタン : MonoBehaviour
{

    public GameObject Reciever;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseOver()
    {
            if (Input.GetMouseButtonDown(0))
            {
                Reciever.gameObject.SendMessage("ひだりボタンうしろにもどれ");
            }
    }


}
