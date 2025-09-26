using JetBrains.Annotations;
using UnityEngine;

public class Worker : MonoBehaviour
{
    private float income = 2f;
    public bool buyed = false;
    public void boostIncome()
    {
        income *= income;
    }
    public void disableBoostIncome()
    {
        income =2f;
    }
    public float getWorkerIncome()
    {
        return income;
    }
    public void Working()
    {
       Player.instance.totalDuit+=income;
    }
    void Update()
    {
        Working();
        
    }
}
