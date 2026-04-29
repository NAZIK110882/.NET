using UnityEngine;

public class SimpleSteps : MonoBehaviour
{
    [Header("Посилання")]
    public CharacterController controller;
    public AudioSource audioSource;
    public AudioClip[] stepSounds;

    [Header("Налаштування руху")]
    public float walkingBobSpeed = 12f;
    public float walkingBobAmount = 0.05f;
    public float runningBobSpeed = 16f;
    public float runningBobAmount = 0.1f;

    private float defaultY = 0;
    private float timer = 0;
    private bool stepTaken = false;

    void Start()
    {
        // Запам'ятовуємо початкову висоту камери
        defaultY = transform.localPosition.y;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            audioSource.PlayOneShot(stepSounds[0]);
        }

        float speed = new Vector3(controller.velocity.x, 0, controller.velocity.z).magnitude;

      
        float inputMag = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")).magnitude;

        if (speed > 0.1f || inputMag > 0.1f)
        {
            
            bool isRunning = Input.GetKey(KeyCode.LeftShift);
            float currentBobSpeed = isRunning ? runningBobSpeed : walkingBobSpeed;
            float currentBobAmount = isRunning ? runningBobAmount : walkingBobAmount;

            timer += Time.deltaTime * currentBobSpeed;

          
            float newY = defaultY + Mathf.Sin(timer) * currentBobAmount;
            transform.localPosition = new Vector3(transform.localPosition.x, newY, transform.localPosition.z);

            
            if (Mathf.Sin(timer) < -0.8f) 
            {
                if (!stepTaken)
                {
                    PlayFootstep();
                    stepTaken = true;
                }
            }
            else
            {
                stepTaken = false;
            }
        }
        else
        {
            timer = 0;
            stepTaken = false;
            transform.localPosition = Vector3.Lerp(transform.localPosition, new Vector3(transform.localPosition.x, defaultY, transform.localPosition.z), Time.deltaTime * 5f);
        }
    }

    void PlayFootstep()
    {
        if (stepSounds.Length > 0 && audioSource != null)
        {
            int n = Random.Range(0, stepSounds.Length);
            audioSource.PlayOneShot(stepSounds[n]);
        }
    }
}