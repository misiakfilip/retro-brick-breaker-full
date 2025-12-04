//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;

//public class SesjaUI : MonoBehaviour
//{
//    [Header("Teksty")]
//    public Text zyciaText;
//    public Text wynikText;
//    public Text topWynikText;

//    [Header("Combo i bonusy")]
//    public Text comboText;
//    public Text rowBonusText;
//    public ParticleSystem comboParticlePrefab;
//    public ParticleSystem rowBonusParticlePrefab;

//    [Header("Animacja")]
//    public float pulseScale = 1.3f;
//    public float pulseDuration = 0.25f;

//    // trzymamy referencje do uruchomionych coroutine, żeby uniknąć nakładania się animacji
//    private Dictionary<Text, Coroutine> activePulses = new Dictionary<Text, Coroutine>();

//    private void Start()
//    {
//        if (comboText != null) comboText.text = "";
//        if (rowBonusText != null) rowBonusText.text = "";
//    }

//    public void UpdateUI(int zycia, int wynik, int topWynik)
//    {
//        if (zyciaText != null)
//        {
//            zyciaText.text = zycia.ToString();
//            StartPulse(zyciaText);
//        }

//        if (wynikText != null)
//        {
//            wynikText.text = wynik.ToString();
//            StartPulse(wynikText);
//        }

//        if (topWynikText != null)
//            topWynikText.text = topWynik.ToString();
//    }

//    public void ShowCombo(int comboCount)
//    {
//        if (comboText == null) return;

//        comboText.text = "Combo x" + comboCount;
//        StartPulse(comboText);
//        StartCoroutine(FadeOutText(comboText, 1.5f));

//        if (comboParticlePrefab != null)
//        {
//            ParticleSystem ps = Instantiate(comboParticlePrefab, comboText.transform.position, Quaternion.identity, comboText.transform);
//            ps.Play();
//            Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
//        }
//    }

//    public void ShowRowBonus(int bonus)
//    {
//        if (rowBonusText == null) return;

//        rowBonusText.text = "Bonus za rząd: " + bonus;
//        StartPulse(rowBonusText);
//        StartCoroutine(FadeOutText(rowBonusText, 2f));

//        if (rowBonusParticlePrefab != null)
//        {
//            ParticleSystem ps = Instantiate(rowBonusParticlePrefab, rowBonusText.transform.position, Quaternion.identity, rowBonusText.transform);
//            ps.Play();
//            Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
//        }
//    }

//    private IEnumerator FadeOutText(Text textElement, float duration)
//    {
//        float elapsed = 0f;
//        Color originalColor = textElement.color;

//        while (elapsed < duration)
//        {
//            elapsed += Time.deltaTime;
//            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
//            textElement.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
//            yield return null;
//        }

//        textElement.text = "";
//        textElement.color = originalColor;
//    }

//    private void StartPulse(Text text)
//    {
//        // jeśli już trwa pulsowanie tego tekstu — przerywamy je
//        if (activePulses.ContainsKey(text) && activePulses[text] != null)
//        {
//            StopCoroutine(activePulses[text]);
//            text.transform.localScale = Vector3.one; // przywracamy oryginalny rozmiar
//        }

//        activePulses[text] = StartCoroutine(PulseText(text));
//    }

//    private IEnumerator PulseText(Text textElement)
//    {
//        if (textElement == null) yield break;

//        Transform t = textElement.transform;
//        Vector3 originalScale = Vector3.one;
//        Vector3 targetScale = originalScale * pulseScale;

//        // powiększenie
//        float elapsed = 0f;
//        while (elapsed < pulseDuration)
//        {
//            elapsed += Time.deltaTime;
//            t.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / pulseDuration);
//            yield return null;
//        }

//        // powrót
//        elapsed = 0f;
//        while (elapsed < pulseDuration)
//        {
//            elapsed += Time.deltaTime;
//            t.localScale = Vector3.Lerp(targetScale, originalScale, elapsed / pulseDuration);
//            yield return null;
//        }

//        t.localScale = originalScale;
//        activePulses[textElement] = null;
//    }
//}


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SesjaUI : MonoBehaviour
{
    [Header("Teksty")]
    public Text zyciaText;
    public Text wynikText;
    public Text topWynikText;

    [Header("Combo i bonusy")]
    public Text comboText;
    public Text rowBonusText;
    public ParticleSystem comboParticlePrefab;
    public ParticleSystem rowBonusParticlePrefab;

    [Header("Dźwięki")]
    public AudioClip comboSound;
    public AudioClip bonusSound;
    public AudioClip zycieSound;
    public AudioClip wynikSound;
    public float soundPitchVariance = 0.1f;

    private AudioSource audioSource;

    [Header("Animacja")]
    public float pulseScale = 1.3f;
    public float pulseDuration = 0.25f;

    [Header("Kolory błysku")]
    public Color pulseColorDefault = Color.yellow;
    public Color pulseColorZycia = Color.red;
    public Color pulseColorWynik = Color.yellow;
    public Color pulseColorBonus = Color.green;

    private Dictionary<Text, Coroutine> activePulses = new Dictionary<Text, Coroutine>();
    private Dictionary<Text, Color> originalColors = new Dictionary<Text, Color>();

    private void Start()
    {
        if (comboText != null) comboText.text = "";
        if (rowBonusText != null) rowBonusText.text = "";

        if (zyciaText != null) originalColors[zyciaText] = zyciaText.color;
        if (wynikText != null) originalColors[wynikText] = wynikText.color;
        if (topWynikText != null) originalColors[topWynikText] = topWynikText.color;
        if (comboText != null) originalColors[comboText] = comboText.color;
        if (rowBonusText != null) originalColors[rowBonusText] = rowBonusText.color;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    public void UpdateUI(int zycia, int wynik, int topWynik)
    {
        if (zyciaText != null)
        {
            zyciaText.text = zycia.ToString();
            StartPulse(zyciaText, pulseColorZycia);
            PlaySound(zycieSound);
        }

        if (wynikText != null)
        {
            wynikText.text = wynik.ToString();
            StartPulse(wynikText, pulseColorWynik);
            PlaySound(wynikSound);
        }

        if (topWynikText != null)
            topWynikText.text = topWynik.ToString();
    }

    public void ShowCombo(int comboCount)
    {
        if (comboText == null) return;

        comboText.text = "Combo x" + comboCount;
        StartPulse(comboText, pulseColorDefault);
        StartCoroutine(FadeOutText(comboText, 1.5f));
        PlaySound(comboSound);

        if (comboParticlePrefab != null)
        {
            ParticleSystem ps = Instantiate(comboParticlePrefab, comboText.transform.position, Quaternion.identity, comboText.transform);
            ps.Play();
            Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
        }
    }

    public void ShowRowBonus(int bonus)
    {
        if (rowBonusText == null) return;

        rowBonusText.text = "Bonus za rząd: " + bonus;
        StartPulse(rowBonusText, pulseColorBonus);
        StartCoroutine(FadeOutText(rowBonusText, 2f));
        PlaySound(bonusSound);

        if (rowBonusParticlePrefab != null)
        {
            ParticleSystem ps = Instantiate(rowBonusParticlePrefab, rowBonusText.transform.position, Quaternion.identity, rowBonusText.transform);
            ps.Play();
            Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
        }
    }

    private IEnumerator FadeOutText(Text textElement, float duration)
    {
        float elapsed = 0f;
        Color originalColor = originalColors.ContainsKey(textElement) ? originalColors[textElement] : textElement.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            textElement.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }

        textElement.text = "";
        textElement.color = originalColor;
    }

    private void StartPulse(Text text, Color flashColor)
    {
        if (activePulses.ContainsKey(text) && activePulses[text] != null)
        {
            StopCoroutine(activePulses[text]);
            text.transform.localScale = Vector3.one;
            if (originalColors.ContainsKey(text))
                text.color = originalColors[text];
        }

        activePulses[text] = StartCoroutine(PulseText(text, flashColor));
    }

    private IEnumerator PulseText(Text textElement, Color flashColor)
    {
        if (textElement == null) yield break;

        Transform t = textElement.transform;
        Vector3 originalScale = Vector3.one;
        Vector3 targetScale = originalScale * pulseScale;

        Color startColor = originalColors.ContainsKey(textElement) ? originalColors[textElement] : textElement.color;
        Color peakColor = flashColor;

        float elapsed = 0f;

        // faza powiększenia i rozbłysku
        while (elapsed < pulseDuration)
        {
            elapsed += Time.deltaTime;
            float tLerp = elapsed / pulseDuration;
            t.localScale = Vector3.Lerp(originalScale, targetScale, tLerp);
            textElement.color = Color.Lerp(startColor, peakColor, tLerp);
            yield return null;
        }

        // faza powrotu
        elapsed = 0f;
        while (elapsed < pulseDuration)
        {
            elapsed += Time.deltaTime;
            float tLerp = elapsed / pulseDuration;
            t.localScale = Vector3.Lerp(targetScale, originalScale, tLerp);
            textElement.color = Color.Lerp(peakColor, startColor, tLerp);
            yield return null;
        }

        t.localScale = originalScale;
        textElement.color = startColor;
        activePulses[textElement] = null;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null || audioSource == null) return;

        audioSource.pitch = 1f + Random.Range(-soundPitchVariance, soundPitchVariance);
        audioSource.PlayOneShot(clip);
    }
}
