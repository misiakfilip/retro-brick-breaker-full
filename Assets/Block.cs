//using UnityEngine;

//[RequireComponent(typeof(SpriteRenderer))]
//public class Block : MonoBehaviour
//{
//    [Header("Statystyki bloku")]
//    public int maxHP = 2;
//    public int points = 10;

//    [Header("Sprite'y")]
//    public Sprite fullSprite;
//    public Sprite crackedSprite;

//    [Header("Efekty cząsteczek")]
//    public GameObject destroyParticles;

//    private int currentHP;
//    private SpriteRenderer sr;
//    public Color blockColor;

//    private void Awake()
//    {
//        sr = GetComponent<SpriteRenderer>();
//    }

//    private void Start()
//    {
//        currentHP = maxHP;

//        // ustawienie sprite i koloru początkowego
//        if (fullSprite != null)
//            sr.sprite = fullSprite;

//        //blockColor = Color.red;
//        sr.color = blockColor;
//    }

//    private void OnCollisionEnter2D(Collision2D collision)
//    {
//        if (collision.gameObject.CompareTag("piłka"))
//        {
//            TakeDamage(1);
//        }
//    }

//    public void TakeDamage(int dmg)
//    {
//        currentHP -= dmg;

//        // zmiana sprite przy połowie życia
//        if (currentHP <= maxHP / 2 && crackedSprite != null)
//        {
//            sr.sprite = crackedSprite;
//            sr.color = blockColor; // zachowanie koloru bloku
//        }

//        if (currentHP <= 0)
//        {
//            // tworzymy cząsteczki w miejscu bloku
//            if (destroyParticles != null)
//            {
//                GameObject particles = Instantiate(destroyParticles, transform.position, Quaternion.identity);

//                // opcjonalnie dopasuj kolor do bloku
//                ParticleSystem ps = particles.GetComponent<ParticleSystem>();
//                var main = ps.main;
//                main.startColor = blockColor;

//                Destroy(particles, 2f); // usuń po 2 sekundach
//            }
//            // dodanie punktów
//            Sesja sesja = FindObjectOfType<Sesja>();
//            if (sesja != null)
//                sesja.PodniesWynik(points, this.gameObject);

//            // losowy power-up z 20% szansą
//            if (Random.value < 0.2f)
//            {
//                GameObject puPrefab = PowerUpManager.Instance.GetRandomPowerUpPrefab();
//                Instantiate(puPrefab, transform.position, Quaternion.identity);
//            }

//            Destroy(gameObject);
//        }
//    }
//}

using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Block : MonoBehaviour
{
    [Header("Statystyki bloku")]
    public int maxHP = 2;
    public int points = 10;

    [Header("Sprite'y")]
    public Sprite fullSprite;
    public Sprite crackedSprite;

    [Header("Efekty cząsteczek")]
    public GameObject destroyParticles;

    private int currentHP;
    private SpriteRenderer sr;
    public Color blockColor;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        currentHP = maxHP;

        if (fullSprite != null)
            sr.sprite = fullSprite;

        sr.color = blockColor;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("piłka"))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int dmg)
    {
        currentHP -= dmg;

        if (currentHP <= maxHP / 2 && crackedSprite != null)
        {
            sr.sprite = crackedSprite;
            sr.color = blockColor;
        }

        if (currentHP <= 0)
        {
            if (destroyParticles != null)
            {
                GameObject particles = Instantiate(destroyParticles, transform.position, Quaternion.identity);
                ParticleSystem ps = particles.GetComponent<ParticleSystem>();
                var main = ps.main;
                main.startColor = blockColor;
                Destroy(particles, 2f);
            }

            Sesja sesja = FindObjectOfType<Sesja>();
            if (sesja != null)
                sesja.PodniesWynik(points, this.gameObject);

            // Losowy power-up z 20% szansą (teraz tylko jeden prefab)
            if (Random.value < 0.2f)
            {
                GameObject pu = Instantiate(PowerUpManager.Instance.powerUpPrefab, transform.position, Quaternion.identity);
                PowerUp p = pu.GetComponent<PowerUp>();
                p.SetRandomType();
            }

            Destroy(gameObject);
        }
    }
}
