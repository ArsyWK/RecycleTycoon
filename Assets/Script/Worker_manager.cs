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
    
    public List<GameObject> activeWorker;
    public List<GameObject> reserveWorker;
    private int totalWorkerMoney;
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
        foreach (var item in reserveWorker)
        {
            item.gameObject.SetActive(false);
        }
    }

    public void PlaceWorker(Transform Workerposition)
    {
       int index = 0;
        if (index >= reserveWorker.Count)
        {
            index = reserveWorker.Count;
        }
        else
        {
            activeWorker.Add(reserveWorker[index]);
        }
        index++;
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
