using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    //vector 2 maken voor de sens
    private Vector2 _mouseInput;
    //2 floats voor sensitivty
    public float sensX, sensY;
    //voor player orentation
    public Transform orientation;
    float xRotation, yRotation;
    //bij starten
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    //elke frame word dit gedaan
    private void Update()
    {
        //variabelen
        float mouseX, mouseY;

        //mouse input krijgen
        mouseX = _mouseInput.x * sensX;
        mouseY = _mouseInput.y * sensY;

        //van elkaar aftrekken
        yRotation += mouseX;
        xRotation -= mouseY;

        //max zetten voor omhoog en omlaag kijken
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        //rotatie van camera en orentatie 
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);

    }
    public void OnLook(InputAction.CallbackContext context)
    {
        _mouseInput = context.ReadValue<Vector2>();
    }
}
