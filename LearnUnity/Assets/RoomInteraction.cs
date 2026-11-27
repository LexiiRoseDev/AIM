using UnityEngine;
using UnityEngine.InputSystem;

public class RoomInteraction : MonoBehaviour
{
    public Transform doorPivot; // Drag door here.
    public float openAngle = 90f; // The angle the door opens.
    private bool doorIsOpen = false; // The door starts closed.

    public Transform lightSwitch;
    public Light roomLight;
    public Transform switchLever;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame == false)
        {
            return;
        }

        Ray ray = new Ray(transform.position, transform.forward); // Aim straight ahead from the camera.
        RaycastHit hit;
        bool didHit = Physics.Raycast(ray, out hit, 3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        if (didHit == false)
        {
            return;
        }

        Transform target = hit.collider.transform;

        if (target.IsChildOf(doorPivot))
        {
            if (doorIsOpen)
            {
                doorPivot.Rotate(0f, openAngle, 0f, Space.Self); // -openAngle changes direction of door opening.
                doorIsOpen = false;
            }
            else
            {
                doorPivot.Rotate(0f, -openAngle, 0f, Space.Self);
                doorIsOpen = true;
            }
        }

        if (target.IsChildOf(lightSwitch))
        {
            if (roomLight.enabled)
            {
                roomLight.enabled = false;
                switchLever.Rotate(0f, 0f, openAngle, Space.Self);
            }
            else
            {
                switchLever.Rotate(0f, 0f, -openAngle, Space.Self);
                roomLight.enabled = true;
            }
            return;
        }
    }
}
