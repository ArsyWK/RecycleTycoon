using System.Collections.Generic;
using System.Xml.Schema;
using Unity.VisualScripting;
using UnityEngine;
using DG.Tweening;
using System.Linq;

public class Worker_manager : MonoBehaviour
{
    public static Worker_manager instance;
    public float total = 0f;
    
    private List<GameObject> activeWorker;
    private List<GameObject> reserveWorker;
    private int totalWorkerMoney;
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
        foreach (var worker in reserveWorker)
        {
            worker.gameObject.SetActive(false);
        }
    }


    public List<GameObject> getReserveWorker()
    {
        return reserveWorker;
    }
     public List<GameObject> getActiveWorker()
    {
        return activeWorker;
    }
    public int getReserveWorkerCount()
    {
        return reserveWorker.Count;
    }
     public int getActiveWorkerCount()
    {
        return activeWorker.Count; 
    }
    public void AddReserveWorker(GameObject obj)
    {
        reserveWorker.Add(obj);
    }
    public void AddActiveWorker(GameObject obj)
    {
        activeWorker.Add(obj);
    }
    public void RemoveWorker(GameObject Worker)
    {
        activeWorker.Remove(Worker);
        Destroy(Worker);
    }

    public void getTotalWorkerMoney()
    {
        activeWorker.ForEach(obj => total = obj.GetComponent<Worker>().getWorkerIncome());
    }
 

    public void activateBoost()
    {
        this.BroadcastMessage("boostIncome");
        //item.instance.boostDuration ==0 ? this.BroadcastMessage("disableBoostIncome");
    }
}
