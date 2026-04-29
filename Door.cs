using UnityEngine;
using System.Collections;

public class Door : MonoBehaviour
{
    private bool isOpen = false;
    private Quaternion closedRot;
    private Quaternion openRot;

    public float smooth = 4f;
    public float angle = -90f;

    [Header("Sound Settings")]
    public AudioSource audioSource;
    public AudioClip openSound;
    public AudioClip closeSound;

    [Header("Screamer Settings")]
    public GameObject monster;
    public AudioSource screamerAudio;
    private bool screamerTriggered = false;

    void Start()
    {
        closedRot = transform.localRotation;
        openRot = closedRot * Quaternion.Euler(0, angle, 0);

        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        if (monster != null) monster.SetActive(false);
    }

    void Update()
    {
        Quaternion target = isOpen ? openRot : closedRot;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * smooth);
    }

    public void ToggleDoor() // Ќазвемо так, щоб не плутати з ≥ншими
    {
        Debug.Log("ƒвер≥ активован≥! „ас з початку: " + Time.timeSinceLevelLoad);

        if (Time.timeSinceLevelLoad < 1.0f) // «б≥льшимо до 1 секунди дл€ тесту
        {
            Debug.Log("—працював захист в≥д старту!");
            return;
        }

        isOpen = !isOpen; // «м≥нюЇмо стан: €кщо були закрит≥ Ч в≥дкриваЇмо, ≥ навпаки

        if (audioSource != null)
        {
            audioSource.enabled = true;
            AudioClip clipToPlay = isOpen ? openSound : closeSound;
            if (clipToPlay != null) audioSource.PlayOneShot(clipToPlay);
        }

        // —кример спрацьовуЇ “≤Ћ№ » при в≥дкритт≥ ≥ “≤Ћ№ » один раз
        if (isOpen && !screamerTriggered)
        {
            screamerTriggered = true;
            StartCoroutine(ActivateScreamer());
        }
    }

    IEnumerator ActivateScreamer()
    {
        yield return new WaitForSeconds(0.05f);

        if (monster != null)
        {
            monster.SetActive(true);

            Animator anim = monster.GetComponent<Animator>();
            if (anim != null)
            {
                anim.Play("Run To Dive", 0, 0f);
                anim.speed = 1f;
            }

            Vector3 startPos = monster.transform.position;
            Camera mainCam = Camera.main;

            if (mainCam != null)
            {
                Vector3 cameraPos = mainCam.transform.position;

                // --- ¬»ѕ–ј¬Ћ≈ЌЌя ¬»—ќ“» ---
                // ћи беремо позиц≥ю камери ≥ в≥дн≥маЇмо 0.6f (опускаЇмо ц≥ль нижче очей)
                // “ак монстр при стрибку влучить точно в екран, а не перелетить через голову
                Vector3 lowerTarget = new Vector3(cameraPos.x, cameraPos.y - 0.9f, cameraPos.z);

                // Ћетимо трохи "в обличч€" (0.2м перед камерою)
                Vector3 targetPos = lowerTarget + (mainCam.transform.forward * 0.2f);

                // ѕоворот монстра суворо на гравц€
                monster.transform.LookAt(new Vector3(cameraPos.x, monster.transform.position.y, cameraPos.z));

                float elapsed = 0f;
                float duration = 0.35f;

                while (elapsed < duration)
                {
                    float t = elapsed / duration;
                    float speedCurve = t * (2 - t);

                    monster.transform.position = Vector3.Lerp(startPos, targetPos, speedCurve);

                    elapsed += Time.deltaTime;
                    yield return null;
                }
            }
        }

        if (screamerAudio != null) screamerAudio.Play();

        yield return new WaitForSeconds(1.0f);
        if (monster != null) monster.SetActive(false);
    }
}