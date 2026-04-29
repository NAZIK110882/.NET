using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Налаштування руху")]
    public float walkSpeed = 3.0f;
    public float mouseSensitivity = 2.0f;
    public float gravity = -9.81f;

    [Header("Посилання")]
    public CharacterController controller;
    public Transform cameraTransform;
    public Animator anim;

    private float xRotation = 0f;
    private Vector3 velocity;

    void Start()
    {
        
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); 

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * walkSpeed * Time.deltaTime);

   
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        
        if (anim != null)
        {
            float currentSpeed = new Vector2(x, z).magnitude;
            anim.SetFloat("Speed", currentSpeed);
        }
    }
}