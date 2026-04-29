using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public Animator anim; 

    public float speed = 8f;
    public float runSpeed = 14f;
    public float gravity = -19.81f;
    public float jumpHeight = 3f;

    Vector3 velocity;
    public bool isGrounded; 

    void Update()
    {
       
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

       
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : speed;

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);

        float horizontalSpeed = new Vector3(controller.velocity.x, 0, controller.velocity.z).magnitude;

        if (anim != null)
        {
            anim.SetFloat("Speed", horizontalSpeed);
        }
   

       
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -10f * gravity);
            if (anim != null)
            {
                anim.SetTrigger("JumpTrigger");
            }
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

    }
}