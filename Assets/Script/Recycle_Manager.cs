using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Recycle_Manager : MonoBehaviour
{
    //index : 0 = metal, 1 = paper, 2= glass, 3 = plastic 
    private Dictionary<string, int[]> RecycleOption = new()
    {
        {"chair",new[] {0,0,0,4}},
        {"cup",new[] {0, 4, 0, 0}},
        {"shoes",new[] { 2, 3, 0, 3}},
        {"backpack",new[] {1, 1, 0 , 5}},
        {"sandals",new[] {0, 0, 0, 4}},
        {"statueprinted",new[] {10, 0, 5, 15}},
        {"Error",new[]{0,0,0,0} }
    };
    
    public List<GameObject> RecycleItemOutput =new();
    public GameObject RecycleCraftPopup;

    // Gameobject Reference
    // public GameObject Chair;
    // public GameObject Cup;
    // public GameObject Shoes;
    // public GameObject Sandals;
    // public GameObject Backpack;
    // public GameObject StatuePrinted;
    List<GameObject> RecycleItem;

    public static Recycle_Manager instance;

    private void Awake()
    {
        RecycleItemOutput = null;
        if (instance == null) instance = this; else Destroy(instance);
    }

    public bool isReadyToCraft(String key)
    {
        var bin = BinController.instance;
        int[] item = RecycleOption[key];
        for (int i = 0; i < 4; i++)
        {
            if (bin.Inventory[i] < item[i])
            {
                return false;
            }
        }
        return true;
    }

    public void Recycling(Dictionary<String,int[]> Dict, String itemName)
    {
        if (Dict == null||!Dict.ContainsKey(itemName)) return;
        bool ReadyCraft= isReadyToCraft(itemName);
    
        if (ReadyCraft)
        {
            foreach (GameObject item in RecycleItem)
            {
                if (item.name.ToLower() == itemName || item.CompareTag(itemName))
                {
                    var Instanced = Instantiate(item, RecycleCraftPopup.transform.position, quaternion.identity);
                    RecycleItemOutput.Add(Instanced);
                }
            }
        }
    }
}
