using Unity.Mathematics;
using UnityEngine;

public class JoystickFollower : MonoBehaviour
{
    [SerializeField, Tooltip("Joystick mesh")]
    Joystick interactableComponent;

    void Update()
    {
        Follow();
    }

    private void Follow()
    {
        transform.LookAt(interactableComponent.transform.position, transform.up);
        transform.rotation = transform.rotation * Quaternion.Euler(90f, 0f, 0f);
    }
}
