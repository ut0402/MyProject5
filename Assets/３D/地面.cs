using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 地面 : MonoBehaviour
{

    void Start()
    {
        this.transform.position = new Vector3(37, -2f, 0);
    }

    // Update is called once per frame
    void Update()
    {


            this.transform.position -= new Vector3(0, 0, 0.2f);


    }
}
