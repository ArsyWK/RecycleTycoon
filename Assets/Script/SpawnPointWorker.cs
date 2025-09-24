using System.Collections.Generic;
using DG.Tweening.Core.Easing;
using UnityEngine;

public class SpawnPointWorker : MonoBehaviour
{

    public float price;
    public bool SpawnPointClicked = false;
    int reserveWorker;
    int activeWorker;
    private List<GameObject> workerReserve;
    public Worker workerClass;

    void Start()
    {
        reserveWorker = Worker_manager.instance.getReserveWorkerCount();
        activeWorker = Worker_manager.instance.getActiveWorkerCount();
        workerReserve = Worker_manager.instance.getReserveWorker();
    }
    private void Update()
    {
        var Wm = activeWorker;
        price = Wm switch
        {
            0 => 5f,
            1 => 10f,
            2 => 15f,
            3 => 20f,
            _ => 0f
        };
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
            Worker_manager.instance.AddActiveWorker(workerClass.gameObject);
            workerClass.transform.position = this.gameObject.transform.position;
            workerClass.buyed = true;
        }
        else
        {
            //log "money doesnt enough"
            return;
        }
        
    }
}
