using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float mouseSensitivity;
    //referuje na Input mapu před vytvořenou Unity
    private InputSystem_Actions controls;
    //zatím nic nedělá, je zde pro případ ře něco rozbbiju lol
    public InputAction debugButton;
    //moje Inputy pro movement na hráčovi
    public InputAction Movement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        //přidělí controls na InputSystem_Actions, znám z tutorialu
        controls = new InputSystem_Actions();
        debugButton.Enable();
        Movement.Enable();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMovement();
        cameraRotation();
    }
    private void OnEnable()
    {
        //spustí controls na hráčovi
        controls.Player.Enable();
    }
    void cameraRotation()
    {
        //referuje na Input mapu, specificky na část zodpovědnou za trackovaní pohybu myši
        Vector2 cameraRotation = controls.Player.Look.ReadValue<Vector2>();
        //vytvoří hodnotu pro budoucí rotaci na základě hodnost z pohybu myši
        float rotationInputY = cameraRotation.x;
        //otočí hráčem za pomocí myši, jelikož camera je child object hráče, otocí se tak i kamera
        transform.Rotate(0, rotationInputY * mouseSensitivity * Time.deltaTime, 0);
    }
    void PlayerMovement()
    {
        //
        Vector3 MoveInput = Movement.ReadValue<Vector3>();
        transform.Translate(Vector3.forward * speed * MoveInput.z * Time.deltaTime);
        transform.Translate(Vector3.left * speed * MoveInput.x * Time.deltaTime);
    }
}
