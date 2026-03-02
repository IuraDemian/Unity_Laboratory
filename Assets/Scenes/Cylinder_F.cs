using UnityEngine;

public class Cylinder_F : MonoBehaviour
{
    public float a = 3f;
    public float speed = 1f;

    private void Update()
    {
        float t = Time.time * speed;
        float x = a * Mathf.Pow(Mathf.Cos(t), 3);
        float y = a * Mathf.Pow(Mathf.Sin(t), 3);
        transform.position = new Vector3(x, y, 0);

    }
}
