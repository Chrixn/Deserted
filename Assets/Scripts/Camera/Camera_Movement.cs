using UnityEngine;
using UnityEngine.InputSystem;

public class Camera_Movement : MonoBehaviour
{

    //bekijk notion document voor uitleg over alles hieronder
    //aangemaakt na dit script dus te lazy voor comments weg te halen


    //dit zorgt ervoor dat de opties hieronder beschikbaar zijn om aan te passen in unity zelf
    //en niet in dit script hele tijd
    [SerializeField]
    //variabelen aanmaken voor de sensitivity 
    private float _sensitivity, _pitch;
    //pitch is eig de angle waarin je die beweegt van wa ik zie
    //geen idee wat vector 2 enz doet nog later uitzoeken
    private Vector2 _mouseInput;
    //bij runnen van me script
    private void Start()
    {
        //dit zorgt ervoor dat als je in de window klikt en de cursor
        //locked is in die window dat die ook daadwerkelijk er niet meer uit kan gaan
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        //maakt die onzichtbaar
    }
    // per frame word dit geupdate
    void Update()
    {
        //zorgt ervoor dat de x input gemultiplied word met de sensitivity
        //dellta time is gwn een ding dat meot gebeuren zodat het fdar blijft op lagere en hogere fps
        //transform.rotate is hier gwn ontohuden wat het doet lol
        transform.Rotate(Vector3.up, _mouseInput.x * _sensitivity);

        //zelfde ma nu met pitch/yaw
        _pitch -= _mouseInput.y * _sensitivity * Time.deltaTime;
        //geen idee wat clamp doet lol die f bij 90 f zegt gwn float
        _pitch -= Mathf.Clamp(_pitch, -90, 90f);
        //again die f voor float de rest idk wat het doet later uitzoeken
        transform.localEulerAngles = new Vector3(-_pitch, transform.localEulerAngles.y, 0f);
    }
    //0 idee wat het doet again opzoeken
    public void OnLook(InputAction.CallbackContext context)
    {
        _mouseInput = context.ReadValue<Vector2>();
    }
}
