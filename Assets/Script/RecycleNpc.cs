using System.Runtime.CompilerServices;
using UnityEngine;


public enum RecycleNpcState
{ Active, Inactive, None }//active means, player is on RecyclePlace or frame

public class RecycleNpc : MonoBehaviour
{
    //npc yang berisi button set active false
    //button akan memengharuhi panel recycle
    private Sprite sprite;
    private GameObject DialogueBox;
    private RecycleNpcState recycleNpcState;
    private int PlayerMoney;

    private void Update() {
        
    }
    private void Awake() {
        recycleNpcState = RecycleNpcState.None;
    }

    private void NpcController()
    {
        if (recycleNpcState == RecycleNpcState.Active)
        {
            // DialogueRun();
        }
        if (recycleNpcState == RecycleNpcState.Inactive)
        {

        }

    }

}
