using UnityEngine;
using System.Collections;

public class SpawnAnimation : MonoBehaviour
{
    [Header("Spawn Animation")]
    public float duration = 0.5f;
    public float spawnHeight = 0.15f;
    public float bounceScale = 1.05f;

    [Header("Floating")]
    public bool floating = true;
    public float floatHeight = 0.015f;
    public float floatSpeed = 1.5f;

    private Vector3 targetPosition;
    private Vector3 floatOrigin;
    private bool spawned = false;

    void OnEnable()
    {
        targetPosition = transform.position;
        floatOrigin = targetPosition;

        // Mulai sedikit di atas
        transform.position = targetPosition + Vector3.up * spawnHeight;

        // Mulai dari ukuran 0
        transform.localScale = Vector3.zero;

        StartCoroutine(SpawnEffect());
    }

    IEnumerator SpawnEffect()
    {
        float timer = 0f;

        while (timer < duration)
        {
            float t = timer / duration;

            // Ease Out Cubic
            t = 1 - Mathf.Pow(1 - t, 3);

            transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);

            transform.position = Vector3.Lerp(
                targetPosition + Vector3.up * spawnHeight,
                targetPosition,
                t);

            timer += Time.deltaTime;
            yield return null;
        }

        // Bounce kecil
        transform.localScale = Vector3.one * bounceScale;
        yield return new WaitForSeconds(0.05f);
        transform.localScale = Vector3.one;

        spawned = true;
    }

    void Update()
    {
        if (!spawned || !floating)
            return;

        Vector3 pos = floatOrigin;
        pos.y += Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = pos;
    }
}