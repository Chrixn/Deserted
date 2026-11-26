using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

//monobehaviour nog aanpassen naar Isowner script
public class PlayerCamera : NetworkBehaviour
{
    //vector 2 maken voor de sens
    private Vector2 _mouseInput;
    //2 floats voor sensitivty
    public float sensX,sensY;
    //voor player orentation
    public Transform orientation;
    float xRotation, yRotation;
    public bool canLook = true;
    // Network-synced yaw (left/right rotation) so other players can see this player's model turn.
    // Everyone can read it, but only the owner (the player who controls this character) can write to it.
    private NetworkVariable<float> _networkYaw = new NetworkVariable<float>(
        0f,                                          // starting value
        NetworkVariableReadPermission.Everyone,      // every client may read the value
        NetworkVariableWritePermission.Owner);       // only the owning client may change it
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
            // Not the owner: apply the yaw received from the owner to this player's orientation,
            // so the model turns the same way the owner is looking
            orientation.rotation = Quaternion.Euler(0, _networkYaw.Value, 0);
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
        // Send the current yaw to the network so the other players receive it
        _networkYaw.Value = yRotation;

    }
    public void OnLook(InputAction.CallbackContext context)
    {
        _mouseInput = context.ReadValue<Vector2>();
    }
}
