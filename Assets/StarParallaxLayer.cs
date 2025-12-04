using UnityEngine;

public class StarParallaxLayer : MonoBehaviour
{
    public Vector2 parallaxSpeed = new Vector2(0.01f, -0.002f);

    private void Update()
    {
        transform.position += new Vector3(parallaxSpeed.x, parallaxSpeed.y, 0) * Time.deltaTime;
    }
}
