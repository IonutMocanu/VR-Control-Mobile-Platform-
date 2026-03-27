using UnityEngine;

public class JoystickColliderDetection : MonoBehaviour
{
    [SerializeField, Tooltip("Joystick mesh")]
    Joystick interactableComponent;

    //Just for debuging
    JoystickMapping joystickMapping = new JoystickMapping();

    private void Start()
    {
        joystickMapping = (JoystickMapping)FindAnyObjectByType(typeof(JoystickMapping));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BazaJoystick"))
        {
            //Debug.Log(joystickMapping.gameObject.transform.localPosition * 100); // determinarea limitelor pentru a realiza maparea
            interactableComponent.ChangeLayerMask("Nothing");
        }
    }
}
