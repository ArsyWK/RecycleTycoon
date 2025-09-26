using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public static Player instance;
    public float totalDuit = 0;
     InputSystem_Actions _control;
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
        _control = new InputSystem_Actions();
       
        _control.Player.Click.performed += ctx =>
        {
            
            Onclick();
        };
        // _control.Player.Click.canceled += ctx =>
        // {
            
        // };
    }
      private void OnEnable() //built in function if this script enabled
    {
        _control.Enable();
    }
    void OnDisable()
    {
        _control.Disable();
    }
    private void Update()
    {

    }
    
   
     public void Onclick()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;
        RaycastHit2D rayhit = Physics2D.GetRayIntersection(Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue()));
        // if (!rayhit.collider) return;
        // Debug.Log("[Debug]OnclickFree" + "" + rayhit.collider.gameObject.name);
        if (rayhit.collider.gameObject.CompareTag("WorkerSpawnPoint"))
        {
            var Worker = rayhit.collider.gameObject.GetComponent<SpawnPointWorker>();
            Worker.SpawnPointClicked = true;
            Worker.PlaceWorker(totalDuit);
            
        }
    }
}
