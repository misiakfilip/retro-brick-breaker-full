//using UnityEngine;

//[RequireComponent(typeof(ParticleSystem))]
//public class StarColorRandomizer : MonoBehaviour
//{
//    public Color[] colors = { Color.white, Color.yellow, Color.cyan, Color.magenta };
//    public float flickerSpeed = 2f;

//    private ParticleSystem ps;
//    private ParticleSystem.MainModule main;

//    void Awake()
//    {
//        ps = GetComponent<ParticleSystem>();
//        main = ps.main;
//    }

//    void Update()
//    {
//        // losowy kolor z tablicy
//        Color targetColor = colors[Random.Range(0, colors.Length)];
//        // lekko migotanie (oscylacja alfa)
//        float alpha = 0.5f + Mathf.PingPong(Time.time * flickerSpeed, 0.5f);
//        targetColor.a = alpha;

//        main.startColor = targetColor;
//    }
//}

using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class StarColorRandomizer : MonoBehaviour
{
    public Color[] colors = { Color.white, Color.yellow, Color.cyan, Color.magenta };
    public float flickerSpeed = 2f;

    private ParticleSystem ps;
    private ParticleSystem.MainModule main;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        main = ps.main;
    }

    void Update()
    {
        Color targetColor = colors[Random.Range(0, colors.Length)];
        float alpha = 0.5f + Mathf.PingPong(Time.time * flickerSpeed, 0.5f);
        targetColor.a = alpha;
        main.startColor = targetColor;
    }
}
