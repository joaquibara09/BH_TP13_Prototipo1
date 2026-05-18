// InteractiveArea.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveArea : MonoBehaviour
{
    public UIManager UIManagerScript;

    void OnTriggerEnter(Collider other)
    {
        Interactable interactableScript = other.GetComponent<Interactable>();
        if (interactableScript != null)
        {
            UIManagerScript.ShowCartelPresione();
        }
    }

    void OnTriggerExit(Collider other)
    {
        UIManagerScript.HideCartelPresione();
    }
}