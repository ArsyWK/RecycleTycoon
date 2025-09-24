using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DragSystem : MonoBehaviour
{
    private Vector3 offset;
    private bool isDragging = false;
    private Camera cam;
    private Vector3 lastValidPosition;

    private void Awake()
    {
        cam = Camera.main;
    }

    private void OnMouseDown()
    {
        if (GameState.instance.state != gameState.Playing) return;

        isDragging = true;

        Vector3 mouseWorldPos = cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = transform.position.z;
        offset = transform.position - mouseWorldPos;

       
        lastValidPosition = transform.position;

        Env_manager.instance.currentDragTrash = this.gameObject;
        GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.7f);
    }

    private void OnMouseDrag()
    {
        if (!isDragging || GameState.instance.trashDragState != Trashdrag.draggin) return;

        Vector3 mouseWorldPos = cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = transform.position.z;

        transform.position = mouseWorldPos + offset;

        
        if (!GetComponent<Trash>().isCurrentlyOverlapping)
        {
            lastValidPosition = transform.position;
        }
    }

    private void OnMouseUp()
    {
        if (!isDragging) return;

        isDragging = false;
        GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
        Env_manager.instance.currentDragTrash = null;

        if (!GetComponent<Trash>().isCurrentlyOverlapping)
        {
           
            transform.position = lastValidPosition;
        }
    }
}
