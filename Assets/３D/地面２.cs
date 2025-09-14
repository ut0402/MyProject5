using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 地面２ : MonoBehaviour
{

    void Start()
    {
        this.transform.position = new Vector3(37, -2f, 482);
    }

    // Update is called once per frame
    void Update()
    {

        if (this.transform.position.z > -300)
        {
            this.transform.position -= new Vector3(0, 0, 0.2f);
        }

    }
}
