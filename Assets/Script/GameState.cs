using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState instance;
    public gameState state { get; set; }
    public Trashdrag trashDragState { get; set; }
    public sceneState sceneState { get; set; }
    public bool isDialogue;
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
    }
}
