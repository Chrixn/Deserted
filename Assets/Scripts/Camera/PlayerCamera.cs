using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class PlayerCamera : MonoBehaviour 
{
   //2 floats voor sensitivty
    public float sensX,sensY;
    //voor player orentation
    public Transform orientation;
    float xRotation,yRotation;
    
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void Update()
    {
        //variabelen
        float mouseX, mouseY;

        //mouse input krijgen
        mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        //van elkaar aftrekken
        yRotation += mouseX;
        xRotation -= mouseY;
        //max zetten voor omhoog en omlaag kijken
        xRotation = Mathf.Clamp(xRotation,-90f, 90f);

        //rotatie van camera en orentatie 
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);

    }
        
}
