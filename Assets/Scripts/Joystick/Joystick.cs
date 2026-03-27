using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Joystick : XRGrabInteractable
{
    [SerializeField, Tooltip("Parent game object")]
    GameObject parentGameObject;

    [SerializeField,Range(0f, 3f), Tooltip("The time for the joystick to go back in the initial position")]
    float durationFallBack;


    public bool isGrabed;

    Vector3 initialPosition; 

    void Start()
    {
        initialPosition = transform.localPosition;
        Debug.Log(initialPosition.ToString());
        isGrabed = false;
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        isGrabed = true;
        transform.parent = parentGameObject.transform;
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        isGrabed = false;
        StartCoroutine(ReturnToInitialPosition());
        ChangeLayerMask("Grab");
    }

    private System.Collections.IEnumerator ReturnToInitialPosition()
    {
        float timeElapsed = 0f;

        while (timeElapsed < durationFallBack)
        {
            float t = timeElapsed / durationFallBack;

            transform.localPosition = Vector3.Lerp(transform.localPosition, initialPosition, t);
            timeElapsed += Time.deltaTime; 

            yield return null;
        }

        transform.localPosition = initialPosition;
    }

    public void ChangeLayerMask(string layerMask)
    {
        this.interactionLayers = InteractionLayerMask.GetMask(layerMask);
    }
}
