using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public float distance = 3f;

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hit;

          
            if (Physics.Raycast(ray, out hit, distance))
            {
                Door door = hit.collider.GetComponent<Door>();
                if (door != null)
                {
                    door.ToggleDoor();
                }
            }
        }
    }
}