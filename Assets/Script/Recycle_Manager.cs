using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Recycle_Manager : MonoBehaviour
{
    //index = 0 = metal, 1 = paper, 2= glass, 3 = plastic 
    public int[] chair = { 0, 0, 0, 4 };
    public int[] table = { 4, 0, 4, 3 };
    public int[] shoes = { 0, 0, 3, 3 };
    public List<GameObject> RecycleItemOutput;
    public GameObject RecycleCraftPopup;
    public GameObject Chair;
    public GameObject Table;
    public GameObject Shoes;
    public static Recycle_Manager instance;

    private void Awake()
    {
        RecycleItemOutput = null;
        if (instance == null) instance = this; else Destroy(instance);
    }

    public bool turnToChair()
    {
        var bin = BinController.instance;
        for (int i = 0; i < 4; i++)
        {
            if (bin.Inventory[i] < chair[i])
            {
                return false;
            }
        }
        return true;
    }

    public bool turnToTable()
    {
        var bin = BinController.instance;
        for (int i = 0; i < 4; i++)
        {
            if (bin.Inventory[i] < table[i])
            {
                return false;
            }
        }
        return true;
    }

    public bool turnToShoes()
    {
        var bin = BinController.instance;
        for (int i = 0; i < 4; i++)
        {
            if (bin.Inventory[i] < shoes[i])
            {
                return false;
            }
        }
        return true;
    }

    public void Recycling(String name)
    {
        if (name == null) return;
        if (name == "Chair" || name == "Table" || name == "Shoes")
        {
            if (name == "Chair" && turnToChair() == true)
            {
                var chairInstanced = Instantiate(Chair, RecycleCraftPopup.transform.position, quaternion.identity);
                RecycleItemOutput.Add(chairInstanced);
            }

            if (name == "Table" && turnToTable() == true)
            {
                var TableInstanced = Instantiate(Table, RecycleCraftPopup.transform.position, quaternion.identity);
                RecycleItemOutput.Add(TableInstanced);
            }

            if (name == "Shoes" && turnToShoes() == true)
            {
                var ShoesInstanced = Instantiate(Shoes, RecycleCraftPopup.transform.position, quaternion.identity);
                RecycleItemOutput.Add(ShoesInstanced);
            }
        }
    }

}
