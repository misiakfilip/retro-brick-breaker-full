using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Kontroloer : MonoBehaviour
{
    [SerializeField] float predkosc = 10f;
    [SerializeField] Vector2 kierunek = new Vector2(1, 4);
    [SerializeField] GameObject pilkaPrefab;

    [Header("Trudność")]
    public int levelNumber = 1;
    [SerializeField] float basePredkosc = 30f;
    [SerializeField] float basePaddleWidth = 3f;
    private float originalPaddleWidth;

    Rigidbody2D rb2D;
    Vector3 pilkaOfset;
    List<pilka> activeBalls = new List<pilka>();

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        pilka pilka = GetComponentInChildren<pilka>();
        originalPaddleWidth = transform.localScale.x;
        pilkaOfset = pilka.transform.position - transform.position;
        if (pilka != null) activeBalls.Add(pilka);

        ApplyDifficulty();
    }

    void Update()
    {
        rb2D.velocity = new Vector2(Input.GetAxis("Horizontal") * predkosc, 0);

        if (transform.childCount > 0 && Input.GetButtonDown("Jump"))
        {
            pilka pilka = GetComponentInChildren<pilka>();
            if (pilka != null) pilka.strzal(kierunek);
        }

        if (Input.GetButtonDown("Fire1"))
        {
            ResetPilki();
        }
    }

    public void ResetPilki()
    {
        pilka pilka = Instantiate(pilkaPrefab).GetComponent<pilka>();
        pilka.transform.parent = transform;
        pilka.transform.position = transform.position + pilkaOfset;
        activeBalls.Add(pilka);
    }

    public void ApplyDifficulty()
    {
        predkosc = basePredkosc + levelNumber * 5f;
        float newWidth = Mathf.Max(1f, basePaddleWidth - levelNumber * 0.2f);
        transform.localScale = new Vector3(newWidth, transform.localScale.y, transform.localScale.z);
    }

    public void ResizePaddle(float scale)
    {
        transform.localScale = new Vector3(scale, transform.localScale.y, 1f);
    }

    public void SpawnExtraBalls(int count)
    {
        for (int i = 0; i < count; i++)
        {
            pilka newBall = Instantiate(pilkaPrefab).GetComponent<pilka>();
            newBall.transform.position = transform.position + Vector3.up * 0.5f;
            newBall.strzal(new Vector2(Random.Range(-1f, 1f), 1f));
            activeBalls.Add(newBall);
        }
    }

    public void SpeedUpBalls(float multiplier, float duration)
    {
        StartCoroutine(SpeedUpBallsRoutine(multiplier, duration));
    }

    private IEnumerator SpeedUpBallsRoutine(float multiplier, float duration)
    {
        foreach (var ball in activeBalls)
        {
            if (ball != null) ball.SpeedMultiplier *= multiplier;
        }
        yield return new WaitForSeconds(duration);
        foreach (var ball in activeBalls)
        {
            if (ball != null) ball.SpeedMultiplier /= multiplier;
        }
    }
    public void ApplyPowerUp(PowerUpType type, float duration)
    {
        switch (type)
        {
            case PowerUpType.PaddleIncrease:
                StartCoroutine(PowerUpPaddleScale(basePaddleWidth * 1.5f, duration));
                break;
            case PowerUpType.PaddleDecrease:
                StartCoroutine(PowerUpPaddleScale(basePaddleWidth * 0.7f, duration));
                break;
            case PowerUpType.MultiBall:
                SpawnExtraBalls(2);
                break;
            case PowerUpType.PiercingBall:
                foreach (var ball in FindObjectsOfType<pilka>())
                {
                    ball.SetPiercing(true, duration);
                }
                break;
            case PowerUpType.BallSpeedUp:
                SpeedUpBalls(1.5f, duration);
                break;
        }
    }

    IEnumerator PowerUpPaddleScale(float targetWidth, float duration)
    {
        float originalWidth = transform.localScale.x;
        transform.localScale = new Vector3(targetWidth, transform.localScale.y, 1f);
        yield return new WaitForSeconds(duration);
        transform.localScale = new Vector3(originalWidth, transform.localScale.y, 1f);
    }
    public void ApplyPowerUpReset()
    {
        transform.localScale = new Vector3(basePaddleWidth, transform.localScale.y, 1f);

        // reset wszystkich piłek
        foreach (var ball in FindObjectsOfType<pilka>())
        {
            ball.ResetToNormal();
        }

        // zatrzymaj korutyny z Kontroloer jeśli są (np. laser)
        StopAllCoroutines();
    }
}