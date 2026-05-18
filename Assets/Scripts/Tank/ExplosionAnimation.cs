using System.Collections;
using UnityEngine;

public class ExplosionAnimation : MonoBehaviour
{
    public float duration = 0.5f;

    void Start()
    {
        StartCoroutine(AnimateAndDestroy());
    }

    IEnumerator AnimateAndDestroy()
    {
        var sr = GetComponent<SpriteRenderer>();
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale = Mathf.Lerp(0.2f, 1.5f, t);
            transform.localScale = Vector3.one * scale;
            if (sr != null) sr.color = new Color(1f, 1f, 1f, 1f - t);
            yield return null;
        }

        Destroy(gameObject);
    }
}
