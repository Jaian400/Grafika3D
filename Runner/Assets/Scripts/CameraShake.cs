using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    Coroutine activeShake;
    Vector3 restingLocalPosition;

    void Awake()
    {
        restingLocalPosition = transform.localPosition;
    }

    public static void Shake(float duration = 0.18f, float magnitude = 0.24f)
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return;
        }

        CameraShake shaker = mainCamera.GetComponent<CameraShake>();
        if (shaker == null)
        {
            shaker = mainCamera.gameObject.AddComponent<CameraShake>();
        }

        shaker.StartShake(duration, magnitude);
    }

    void StartShake(float duration, float magnitude)
    {
        if (activeShake != null)
        {
            StopCoroutine(activeShake);
            transform.localPosition = restingLocalPosition;
        }

        activeShake = StartCoroutine(ShakeRoutine(Mathf.Max(0.01f, duration), Mathf.Max(0f, magnitude)));
    }

    IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float strength = 1f - elapsed / duration;
            Vector2 offset = Random.insideUnitCircle * (magnitude * strength);
            transform.localPosition = restingLocalPosition + new Vector3(offset.x, offset.y, 0f);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.localPosition = restingLocalPosition;
        activeShake = null;
    }
}
