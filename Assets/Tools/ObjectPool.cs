using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool instance { get; private set; }

    private Dictionary<String, ObjectPool> Objectpool = new Dictionary<string, ObjectPool>();

    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
    }

    public void CreatePool()
    {
        
    }
}
