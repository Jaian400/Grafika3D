using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private GameObject groundExplosionPrefab;
    [SerializeField] private Material asteroidTrailMaterial;

    void Awake()
    {
        TrailRenderer trail = GetComponent<TrailRenderer>();
        if (trail == null)
        {
            trail = gameObject.AddComponent<TrailRenderer>();
        }

        trail.sharedMaterial = asteroidTrailMaterial;
        trail.time = 0.65f;
        trail.startWidth = 0.9f;
        trail.endWidth = 0.02f;
        trail.minVertexDistance = 0.08f;
        trail.numCapVertices = 4;
        trail.numCornerVertices = 4;
        trail.alignment = LineAlignment.View;
        trail.textureMode = LineTextureMode.Stretch;
        trail.colorGradient = CreateTrailGradient();
        trail.emitting = asteroidTrailMaterial != null;
    }

    Gradient CreateTrailGradient()
    {
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(1f, 0.95f, 0.45f), 0f),
                new GradientColorKey(new Color(1f, 0.35f, 0.04f), 0.45f),
                new GradientColorKey(new Color(0.65f, 0.04f, 0.01f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.8f, 0.55f),
                new GradientAlphaKey(0f, 1f)
            });
        return gradient;
    }

    void OnCollisionEnter(Collision collision)
    {
        Gracz gracz = collision.gameObject.GetComponentInParent<Gracz>();
        if (gracz != null)
        {
            CameraShake.Shake();
            if (!gracz.IsShieldActive && GeneratorPodloza.instancja != null)
            {
                GeneratorPodloza.instancja.graSkonczona = true;
            }
            Destroy(gameObject);
            return;
        }

        if (collision.gameObject.CompareTag("Floor"))
        {
            CameraShake.Shake();
            if (groundExplosionPrefab != null)
            {
                Vector3 impactPoint = collision.contactCount > 0
                    ? collision.GetContact(0).point
                    : transform.position;
                Instantiate(groundExplosionPrefab, impactPoint, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Shield"))
        {
            Destroy(gameObject);
        }
    }
}
