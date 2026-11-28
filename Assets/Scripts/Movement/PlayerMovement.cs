using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
public class PlayerMovement : NetworkBehaviour
{
    //vectors aanmaken voor de movement
    Vector2 _keyInput;
    //animator voor de animations
    Animator _animator;
    //visable maken in de unity editor
    //2 floats voor de directions 
    public float _speed, _jumpForce;

    //om te checken als player de grond raakt voor jump
    private bool _isGrounded;
    private bool _isSprinting;

    public Transform orientation;
    //can move voor dat je niet kan bewegen wanneer je in de inventory bent
    public bool canMove = true;

    //voor de body te bewegen
    Rigidbody rb;

    //on network spawn ipv start 
    public override void OnNetworkSpawn()
    {
        //check als owner is
        if (!IsOwner)
        {
            //zet playerinput uit van andere player als je niet owner bent
            return;
        }
        foreach (Renderer renderer in GetComponentsInChildren<Renderer>())
        {
            renderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        }
        //cant move around while inventory is open
        FindAnyObjectByType<Inventory>().SetPlayerMovement(this);
        GetComponent<PlayerInput>().enabled = true;
        //rigidbody koppelen aan variabeln
        rb = GetComponent<Rigidbody>();
        _animator = GetComponentInChildren<Animator>();
    }
    public void FixedUpdate()
    {
        if (!IsOwner)
        {
            return;

        }
        // Tell the Animator whether the player is on the ground.
        // The Animator uses this to switch to and from the jump animation.
        _animator.SetBool("IsGrounded", _isGrounded);
        //als de inventory open is dan kan je niet bewegen (de y as blijf zo zodat als je valt dat je blijft vallen ookal ben je in inventory)
        if (!canMove)
        {
            _animator.SetFloat("Speed", 0);
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            {
                return;
            }
        }
        //sprintFactor
        //the question mark is a short if- else statement, that if its true it wil return 2f otherwise it will return 1f
        float sprintFactor = _isSprinting ? 2f : 1f;
        //vector 3 voor movement
        //vector moet altijd 3 zijn bij movements want 3 cordinaten
        Vector3 moveDirection, forwardMove, rightMove;

        //forward
        forwardMove = orientation.forward * _keyInput.y;
        //right
        rightMove = orientation.right * _keyInput.x;

        //movedirection 
        moveDirection = (forwardMove + rightMove).normalized;
        //_speed bepalen
        // base speed times sprint factor (1 = walking, 2 = sprinting)
        moveDirection *= _speed * sprintFactor;
        _animator.SetFloat("Speed", _keyInput.magnitude * sprintFactor);
        //doorgeven aan rb
        rb.linearVelocity = new Vector3(moveDirection.x, rb.linearVelocity.y, moveDirection.z);
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        _keyInput = context.ReadValue<Vector2>();
    }
    //functie voor te checken als player de grond wel raakt
    private void OnCollisionStay(Collision collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
        {
            _isGrounded = true;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        _isGrounded = false;
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        //als de action performed dan spring omhoog met een kracht van 5
        if (context.performed && _isGrounded)
        {
            // kracht van 5 toepassen op de rigidbody in de y richting
            rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        }
    }
    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            _isSprinting = true;
        }
        //als de key word losgelaten
        else if (context.canceled)
        {
            _isSprinting = false;
        }
    }
}