using System.Collections.Generic;
using DG.Tweening.Core.Easing;
using UnityEngine;

public class SpawnPointWorker : Worker_manager
{

    public float price;
    public bool SpawnPointClicked = false;
    private List<GameObject> workerReserve;
    public GameObject workerClass;

    void Start()
    {
    
    }
    private void Update()
    {
        int Wm = activeWorker.Count;
        price = 5f+(5 * Wm);

    }
    void OnMouseDown()
    {
        //if gamestate is playing
        // show buy canvas 
    }
     public void PlaceWorker(float currency)
    //buy&place worker by tapping the worker spawn point
    {
        if (currency >= price && SpawnPointClicked == true)
        {
            AddActiveWorker(workerClass.gameObject);
            workerClass.SetActive(SpawnPointClicked);
        }
        else
        {
            //log "money doesnt enough"
            Debug.Log("Money not enough");
            return;
        }
        
    }
}
