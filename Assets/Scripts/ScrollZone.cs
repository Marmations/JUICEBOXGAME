using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ScrollZone : MonoBehaviour
{
    public CameraManager cm;
    public float influ;

    public void OnMouseOver()
    {
        //cm.goal += influ; 
        //no more.
    }
}
