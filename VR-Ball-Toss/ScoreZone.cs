using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ScoreZone : MonoBehaviour
{
    [SerializeField] int points = 1;
    [SerializeField] AudioSource scoreSound;

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        Ball ball = other.GetComponentInParent<Ball>();
        if (ball == null) return;
        if (ball.Velocity.y > 0f) return;
        ScoreManager.Instance.Add(points);
        if (scoreSound != null) scoreSound.Play();
        ball.Respawn();
    }
}