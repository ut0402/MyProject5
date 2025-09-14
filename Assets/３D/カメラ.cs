using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class カメラ : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        this.transform.position = new Vector3(0, 35.7f, -155.6f);

    }

    // Update is called once per frame
    void Update()
    {

        this.transform.position = new Vector3(0, 35.7f, みらいーな3D.Zポジ - 40);


    }
}
