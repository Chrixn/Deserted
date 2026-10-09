using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class CameraHolderScript : MonoBehaviour 
{
    //dit script is zodat de camera altijd beweegt met de player
    public Transform cameraPosition;

    private void Update()
    {
        transform.position = cameraPosition.position;
    }
}
