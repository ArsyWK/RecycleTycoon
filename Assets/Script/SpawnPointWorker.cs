using UnityEngine;

public class SpawnPointWorker : MonoBehaviour
{

    public float price;
    private void Update()
    {
        var Wm = Worker_manager.instance.activeWorker.Count;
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
}
