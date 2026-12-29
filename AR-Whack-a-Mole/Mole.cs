using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Mole : MonoBehaviour
{
    [SerializeField] float hideDepth = 0.25f;
    [SerializeField] float riseTime = 0.15f;
    [SerializeField] int points = 10;
    [SerializeField] ParticleSystem hitFx;
    [SerializeField] AudioClip popSfx;
    [SerializeField] AudioClip hitSfx;

    public bool IsUp { get; private set; }
    public bool IsBusy => routine != null;

    Collider col;
    Coroutine routine;
    Vector3 shownPos, hiddenPos, baseScale;

    void Awake()
    {
        col = GetComponent<Collider>();
        shownPos = transform.localPosition;
        hiddenPos = shownPos + Vector3.down * hideDepth;
        baseScale = transform.localScale;
        HideInstant();
    }

    public void Pop(float stayTime)
    {
        if (IsBusy) return;
        routine = StartCoroutine(PopRoutine(stayTime));
    }

    public void Hit()
    {
        if (!IsUp) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(HitRoutine());
        GameManager.Instance.AddScore(points);
    }

    public void HideInstant()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        IsUp = false;
        col.enabled = false;
        transform.localPosition = hiddenPos;
        transform.localScale = baseScale;
    }

    IEnumerator PopRoutine(float stayTime)
    {
        IsUp = true;
        col.enabled = true;
        if (popSfx) AudioSource.PlayClipAtPoint(popSfx, transform.position);

        yield return Move(shownPos, riseTime);
        yield return new WaitForSeconds(stayTime);

        IsUp = false;
        col.enabled = false;
        yield return Move(hiddenPos, riseTime);
        routine = null;
    }

    IEnumerator HitRoutine()
    {
        IsUp = false;
        col.enabled = false;
        if (hitFx) hitFx.Play();
        if (hitSfx) AudioSource.PlayClipAtPoint(hitSfx, transform.position);

        // squash
        transform.localScale = new Vector3(baseScale.x * 1.3f, baseScale.y * 0.4f, baseScale.z * 1.3f);
        yield return new WaitForSeconds(0.1f);
        transform.localScale = baseScale;

        yield return Move(hiddenPos, 0.1f);
        routine = null;
    }

    IEnumerator Move(Vector3 to, float duration)
    {
        Vector3 from = transform.localPosition;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            transform.localPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / duration));
            yield return null;
        }
        transform.localPosition = to;
    }
}