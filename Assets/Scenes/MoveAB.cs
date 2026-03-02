using UnityEngine;

public class MoveAB : MonoBehaviour
{
    public float speed = 3f;
    public float distance = 5f;
    private Vector3 startPos;
    private bool forward = true;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (forward)
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        else
            transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (Vector3.Distance(startPos, transform.position) >= distance)
            forward = !forward;
    }
}
