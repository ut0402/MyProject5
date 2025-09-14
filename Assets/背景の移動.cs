using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 背景の移動 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        this.transform.position = new Vector3(-0.11f, 0, 0);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        this.transform.Translate(-0.2f, 0, 0);

        if (this.transform.position.x < -45) 
        {
            this.transform.position = new Vector2(42, 0);
        }

    }
}
