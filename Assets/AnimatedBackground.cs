using UnityEngine;

public class AnimatedBackground : MonoBehaviour
{
    public Color color1 = Color.blue;
    public Color color2 = Color.cyan;
    public float speed = 0.5f;

    private Renderer rend;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        if (rend == null) Debug.LogError("Brak Renderer!");
    }

    private void Update()
    {
        float t = Mathf.Sin(Time.time * speed) * 0.5f + 0.5f;
        if (rend != null)
            rend.material.color = Color.Lerp(color1, color2, t);
    }
}
