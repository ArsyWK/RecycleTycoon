using UnityEngine;

public class StartButton : MonoBehaviour
{
    public static StartButton instance;
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
        
    }
    public void startTrashGenerate()
    {
        if (GameState.instance.state == gameState.Playing) return;
        else
        {
            GameState.instance.state = gameState.Playing;
            Env_manager.instance.StartCoroutine(Env_manager.instance.CallRandomTrash());
        }

    }
    public void moveCamera()
    {
        Env_manager.instance.MoveScene(true);
    }
}
