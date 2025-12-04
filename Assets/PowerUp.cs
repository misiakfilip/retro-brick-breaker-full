using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;
    public float duration = 10f;
    [SerializeField] private float fallSpeed = 2f;
    [SerializeField] private GameObject hitParticlesPrefab;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        SetVisualByType();
    }

    private void Update()
    {
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);
        transform.Rotate(Vector3.forward, 90f * Time.deltaTime);

        if (transform.position.y < -6f)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        Kontroloer player = collision.GetComponent<Kontroloer>();
        if (player != null) player.ApplyPowerUp(type, duration);

        if (hitParticlesPrefab != null)
        {
            GameObject hitParticles = Instantiate(hitParticlesPrefab, transform.position, Quaternion.identity);
            ParticleSystem ps = hitParticles.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startColor = GetColorByType(type);
                ps.Play();
                Destroy(hitParticles, ps.main.duration + ps.main.startLifetime.constantMax);
            }
        }

        Destroy(gameObject);
    }

    public void SetRandomType()
    {
        int randomIndex = Random.Range(0, System.Enum.GetValues(typeof(PowerUpType)).Length);
        type = (PowerUpType)randomIndex;
        SetVisualByType();
    }

    private void SetVisualByType()
    {
        if (sr != null)
            sr.color = GetColorByType(type);
    }

    private Color GetColorByType(PowerUpType t)
    {
        return t switch
        {
            PowerUpType.PaddleIncrease => Color.green,
            PowerUpType.PaddleDecrease => Color.red,
            PowerUpType.MultiBall => Color.yellow,
            PowerUpType.PiercingBall => Color.blue,
            PowerUpType.BallSpeedUp => Color.black,
            _ => Color.white
        };
    }
}
