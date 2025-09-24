using UnityEngine;

public class Worker : MonoBehaviour
{
    private float income = 2f;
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
    
}
