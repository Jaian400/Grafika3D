using UnityEngine;

public class ObstacleVerticalMotion : MonoBehaviour
{
    public float height = 20f;
    public float speed = 0.55f;

    Vector3 startPosition;
    float startTime;

    void Start()
    {
        startPosition = transform.localPosition;
        startTime = Time.time;
    }

    void Update()
    {
        float rise = (1f - Mathf.Cos((Time.time - startTime) * speed * Mathf.PI * 2f)) * 0.5f * height;
        transform.localPosition = startPosition + Vector3.up * rise;
    }
}
