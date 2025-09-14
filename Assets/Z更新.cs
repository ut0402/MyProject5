using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Z更新 : MonoBehaviour
{
    public static float Zポジ;
    void Update()
    {
        Zポジ = this.transform.position.z;
    }
}
