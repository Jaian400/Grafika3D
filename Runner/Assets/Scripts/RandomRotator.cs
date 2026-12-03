using UnityEngine;

public class RandomRotator : MonoBehaviour
{
    private float minimumSpeed = 15f;
    private float maximumSpeed = 30f;

    Vector3 rotationSpeed;

    void Start()
    {
        float speed = Random.Range(Mathf.Min(minimumSpeed, maximumSpeed), Mathf.Max(minimumSpeed, maximumSpeed));
        rotationSpeed = Random.onUnitSphere * speed;
    }

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);
    }
}
