using UnityEngine;

public class JoystickMapping : MonoBehaviour
{
    [SerializeField, Tooltip("Joystick mesh")]
    Joystick interactableComponent;

    private Vector3 newPosition;

    // Update is called once per frame
    void Update()
    {
        newPosition = new Vector3(interactableComponent.transform.localPosition.x, 0, interactableComponent.transform.localPosition.z);
        transform.localPosition = newPosition;

        mappingAction();
    }

    private void mappingAction()
    {
        if (transform.localPosition.x * 100 > 2f && transform.localPosition.x * 100 < 15f && transform.localPosition.z * 100 > -2f && transform.localPosition.z * 100 < 2f)
        {
            Debug.Log("Inainte");
        }
        if (transform.localPosition.x * 100 < -2f && transform.localPosition.x * 100 > -15f && transform.localPosition.z * 100 > -2f && transform.localPosition.z * 100 < 2f)
        {
            Debug.Log("Inapoi");
        }
        if(transform.localPosition.x * 100 < 2f && transform.localPosition.x * 100 > -2f && transform.localPosition.z * 100 > -15f && transform.localPosition.z * 100 < -2f)
        {
            Debug.Log("Dreapta");
        }
        if (transform.localPosition.x * 100 < 2f && transform.localPosition.x * 100 > -2f && transform.localPosition.z * 100 > 2f && transform.localPosition.z * 100 < 15f)
        {
            Debug.Log("Stanga");
        }
        if (transform.localPosition.x * 100 > 2f && transform.localPosition.x * 100 < 15f && transform.localPosition.z * 100 > -15f && transform.localPosition.z * 100 < -2f)
        {
            Debug.Log("Inainte-Dreapta");
        }
        if (transform.localPosition.x * 100 < -2f && transform.localPosition.x * 100 > -15f && transform.localPosition.z * 100 > -15f && transform.localPosition.z * 100 < -2f)
        {
            Debug.Log("Inapoi-Dreapta");
        }
        if (transform.localPosition.x * 100 > 2f && transform.localPosition.x * 100 < 15f && transform.localPosition.z * 100 < 15f && transform.localPosition.z * 100 > 2f)
        {
            Debug.Log("Inainte-Stanga");
        }
        if (transform.localPosition.x * 100 < -2f && transform.localPosition.x * 100 > -15f && transform.localPosition.z * 100 > 2f && transform.localPosition.z * 100 < 15f)
        {
            Debug.Log("Inapoi-Stanga");
        }

    }
}
