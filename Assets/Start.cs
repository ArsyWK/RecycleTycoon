using DG.Tweening;
using UnityEngine;

public class StartButton : MonoBehaviour
{
    private void Awake()
    {
    
        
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
        int index = int.Parse(this.gameObject.name);
        var newState = Env_manager.instance.sceneOrder[index];
        var targetPosition = Env_manager.instance.scenePosition[newState];
        Env_manager.instance.cam.transform.DOMove(targetPosition,1f);
        GameState.instance.sceneState = newState;
    }
}
