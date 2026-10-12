using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    //vectors aanmaken voor de movement
    Vector2 _keyInput;
    //2 floats voor de directions 
    public float speed;
    public Transform orientation;
    //voor de body te bewegen
    Rigidbody rb;
    public void Start()
    {
        //rigidbody koppelen aan variabeln
        rb = GetComponent<Rigidbody>();
    }
    public void FixedUpdate()
    {
        //vector 3 voor movement
        //vector moet altijd 3 zijn bij movements want 3 cordinaten
        Vector3 moveDirection, forwardMove, rightMove;

        //forward
        forwardMove = orientation.forward * _keyInput.y;
        //right
        rightMove = orientation.right * _keyInput.x;

        //movedirection 
        moveDirection = forwardMove + rightMove;

        //speed bepalen
        moveDirection *= speed;

        //doorgeven aan rb
        rb.linearVelocity = new Vector3(moveDirection.x, rb.linearVelocity.y, moveDirection.z);
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        _keyInput = context.ReadValue<Vector2>();
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        //als de action performed dan spring omhoog met een kracht van 5
        if (context.performed)
        {
            // kracht van 5 toepassen op de rigidbody in de y richting
            rb.AddForce(Vector3.up * 5, ForceMode.Impulse);
        }
    }
}