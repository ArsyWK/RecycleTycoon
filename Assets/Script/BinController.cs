using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
public class BinController : MonoBehaviour
{
    public static BinController instance;
    public List<GameObject> metal;
    public List<GameObject> paper;
    public List<GameObject> plastic;
    public List<GameObject> glass;
    public int[] Inventory;

    void Update()
    {
        Inventory = new int[] { metal.Count, paper.Count, glass.Count, plastic.Count };
    }
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
    }

    public bool isAllBinFull()
    {
        var Total = metal.Count + paper.Count + plastic.Count + glass.Count;
        return Total>=20;
    }
    public void trashprice()
    {
        //var currenttrashname = mousehit.gameobject.name or moushit.name
        //var price;
        //price = currenttrashname switch
        //"Metal"=>10f
    }

}
