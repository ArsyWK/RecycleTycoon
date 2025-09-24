using System;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    
    private void Update()
    {

        // state = GameState.instance.state switch
        // {
        //     gameState.Playing => ,
        //     gameState.Menu => ,
        //     gameState.Tutorial => ,
        // };
    }
    public void startGame()
    {
        GameState.instance.state = gameState.Playing; 
    }
}
