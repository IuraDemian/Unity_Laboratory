using UnityEngine;

public class Sphere_D : MonoBehaviour
{
    public float radius = 2f;
    public float speed = 1f;

    public float limitX = 3f;   // Ліміт по X
    public float limitY = 3f;   // Ліміт по Y

    void Update()
    {
        float t = Time.time * speed;
        float x = radius * (t * Mathf.Sin(t));
        float y = radius * (1 - Mathf.Cos(t));

        x = Mathf.Clamp(x, -limitX, limitX);
        y = Mathf.Clamp(y, -limitY, limitY);

        transform.position = new Vector3(x, y, 0);
    }
}