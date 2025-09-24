using UnityEngine;

public class Stop : MonoBehaviour
{
    public static Stop instance;
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
       
    }
    public void stopTrashGenerate()
    {
        if (GameState.instance.state == gameState.Playing)
        {   
            
            Env_manager.instance.StopCoroutine(Env_manager.instance.CallRandomTrash());
            GameState.instance.state = gameState.Menu;
            Env_manager.instance.WipeTrash();
        }
    } 
    public void moveCamera()
    {
        Env_manager.instance.MoveScene(false);
    }
}
