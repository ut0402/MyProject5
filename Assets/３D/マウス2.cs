using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class マウス2 : MonoBehaviour
{
    //460-780  1135-1457    45-175

    public GameObject Reciever;

    void Update()
    {
        
        if (Input.GetMouseButtonDown(0) && マウス.mouseY > 45 && マウス.mouseY < 175)
        {
            if (マウス.mouseX > 460 && マウス.mouseX < 780)
            {
                Reciever.gameObject.SendMessage("ひだりボタン3d");

            }

            if (マウス.mouseX > 1135 && マウス.mouseX < 1457)
            {

                Reciever.gameObject.SendMessage("みぎボタン3d");
            }

        }



    }

}
