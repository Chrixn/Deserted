using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

//monobehaviour nog aanpassen naar Isowner script
public class PlayerCamera : NetworkBehaviour
{
    //vector 2 maken voor de sens
    private Vector2 _mouseInput;
    //2 floats voor sensitivty
    public float sensX, sensY;
    //voor player orentation
    public Transform orientation;
    float xRotation, yRotation;
    public bool canLook = true;

    //bij starten
    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            //zet camera en audio listeners uit voor players die niet owner zijn
            //fixt de warnings waren geen ererors
            GetComponent<Camera>().enabled = false;
            GetComponent<AudioListener>().enabled = false;
            return;
        }
        //ja kan niet rondkijken terwijl je in de inventory bent
        FindAnyObjectByType<Inventory>().SetPlayerCamera(this);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    //elke frame word dit gedaan
    private void Update()
    {
       
        if (!IsOwner)
        {
            return;
        }
        if (!canLook)
        {
            return;
        }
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
