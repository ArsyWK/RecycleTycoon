using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player instance;
    public float totalDuit = 0;
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
    }
    private void Update() {
       
    }
}
