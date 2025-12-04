using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class pilka : MonoBehaviour
{
    [SerializeField] private float baseSpeed = 5f;
    private float speed;
    private Rigidbody2D rb2D;
    private AudioSource audioSource;

    public bool isPiercing = false;
    private Coroutine piercingRoutine = null;
    public float SpeedMultiplier = 1f;
    private Coroutine speedRoutine = null;

    private bool lastPiercingState = false;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        speed = baseSpeed;
    }

    private void Update()
    {
        if (rb2D.simulated)
            rb2D.velocity = rb2D.velocity.normalized * (speed * SpeedMultiplier);

        if (isPiercing != lastPiercingState)
        {
            Debug.Log($"[pilka] isPiercing -> {isPiercing} (obj: {name})");
            lastPiercingState = isPiercing;
        }
    }

    public void strzal(Vector2 direction)
    {
        transform.parent = null;
        rb2D.simulated = true;
        rb2D.velocity = direction.normalized * (speed * SpeedMultiplier);
    }

    public void SetSpeed(float newSpeed)
    {
        baseSpeed = newSpeed;
        speed = newSpeed;
    }

    public void SetSpeedMultiplier(float multiplier, float duration = 0f)
    {
        if (speedRoutine != null)
        {
            StopCoroutine(speedRoutine);
            speedRoutine = null;
        }

        SpeedMultiplier = multiplier;

        if (duration > 0f)
            speedRoutine = StartCoroutine(SpeedTimer(duration));
    }

    private IEnumerator SpeedTimer(float duration)
    {
        yield return new WaitForSeconds(duration);
        SpeedMultiplier = 1f;
        speedRoutine = null;
    }

    public void SetPiercing(bool value, float duration = 0f)
    {
        if (value == isPiercing && duration <= 0f) return;

        if (value)
        {
            if (piercingRoutine != null)
            {
                StopCoroutine(piercingRoutine);
                piercingRoutine = null;
            }

            isPiercing = true;
            if (duration > 0f)
                piercingRoutine = StartCoroutine(PiercingTimer(duration));
        }
        else
        {
            if (piercingRoutine != null)
            {
                StopCoroutine(piercingRoutine);
                piercingRoutine = null;
            }
            isPiercing = false;
        }
    }

    private IEnumerator PiercingTimer(float duration)
    {
        yield return new WaitForSeconds(duration);
        isPiercing = false;
        piercingRoutine = null;
    }

    public void ResetToNormal()
    {
        if (piercingRoutine != null) { StopCoroutine(piercingRoutine); piercingRoutine = null; }
        isPiercing = false;
        if (speedRoutine != null) { StopCoroutine(speedRoutine); speedRoutine = null; }
        SpeedMultiplier = 1f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        audioSource?.Play();

        if (!collision.gameObject.CompareTag("cegła")) return;

        Block block = collision.gameObject.GetComponent<Block>();
        if (block == null) return;

        block.TakeDamage(1);

        if (isPiercing)
        {
            Vector2 normal = collision.contacts[0].normal;
            rb2D.velocity = Vector2.Reflect(rb2D.velocity, normal);
        }
    }
}
