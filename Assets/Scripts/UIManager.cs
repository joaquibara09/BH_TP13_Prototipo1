// UIManager.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject goCartelPresione;

    void Start()
    {
        HideCartelPresione();
    }

    public void HideCartelPresione()
    {
        goCartelPresione.SetActive(false);
    }

    public void ShowCartelPresione()
    {
        goCartelPresione.SetActive(true);
    }
}