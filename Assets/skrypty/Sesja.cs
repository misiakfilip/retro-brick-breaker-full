using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Sesja : MonoBehaviour
{
    [SerializeField] private int zyciaStartowe = 3;
    [SerializeField] private SesjaUI sesjaUI;
    public float comboTimeLimit = 2f;

    private int liczbaZyc;
    private int wynik;
    private int topWynik;
    private int combo = 0;
    private float comboTimer = 0f;


    private Dictionary<int, int> rowCounts = new Dictionary<int, int>();

    private void Awake()
    {
        Time.timeScale = 1f;
        if (FindObjectsOfType<Sesja>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        liczbaZyc = zyciaStartowe;
        topWynik = PlayerPrefs.GetInt("topWynik");
        UpdateUI();

        rowCounts.Clear();
        foreach (var cegla in GameObject.FindGameObjectsWithTag("cegła"))
        {
            int row = Mathf.RoundToInt(cegla.transform.position.y * 10f);
            if (!rowCounts.ContainsKey(row)) rowCounts[row] = 0;
            rowCounts[row]++;
        }
    }

    private void Update()
    {
        if (comboTimer > 0f)
            comboTimer -= Time.deltaTime;
        else
            combo = 0;

        var pilki = GameObject.FindGameObjectsWithTag("piłka");

        if (pilki.Length == 0)
        {
            OdejmijZycia();
            GameObject.FindGameObjectWithTag("Player").GetComponent<Kontroloer>().ResetPilki();
        }

        var cegly = GameObject.FindGameObjectsWithTag("cegła");

        if (cegly.Length == 0)
        {
            Time.timeScale = 0f;
            UstawTopWynik();
            SceneManager.LoadScene(6);
            Debug.Log("Wygrana");
        }
    }

    public void PodniesWynik(int baseValue, GameObject destroyedBlock)
    {
        combo++;
        comboTimer = comboTimeLimit;

        int totalPoints = baseValue * combo;
        wynik += totalPoints;

        sesjaUI?.ShowCombo(combo);
        UpdateUI();

        int row = Mathf.RoundToInt(destroyedBlock.transform.position.y * 10f);
        if (rowCounts.ContainsKey(row))
        {
            rowCounts[row]--;
            if (rowCounts[row] <= 0)
            {
                int bonus = baseValue * destroyedBlock.GetComponent<Block>().maxHP * 2;
                wynik += bonus;
                sesjaUI?.ShowRowBonus(bonus);
                UpdateUI();
            }
        }
    }

    public void OdejmijZycia()
    {
        liczbaZyc--;
        if (liczbaZyc <= 0)
        {
            UstawTopWynik();
            Time.timeScale = 0f;
            Destroy(gameObject);
            SceneManager.LoadScene(2);
        }

        Kontroloer player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Kontroloer>();
        player?.ApplyPowerUpReset();

        UpdateUI();
    }

    private void UpdateUI()
    {
        sesjaUI?.UpdateUI(liczbaZyc, wynik, topWynik);
    }

    private void UstawTopWynik()
    {
        PlayerPrefs.SetInt("lastScore", wynik);
        if (wynik > topWynik)
        {
            topWynik = wynik;
            PlayerPrefs.SetInt("topWynik", topWynik);
        }
        PlayerPrefs.Save();
        UpdateUI();
    }
}
