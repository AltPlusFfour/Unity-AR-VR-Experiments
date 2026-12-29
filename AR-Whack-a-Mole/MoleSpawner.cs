using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoleSpawner : MonoBehaviour
{
    [SerializeField] Mole[] moles;
    [SerializeField] Vector2 spawnDelay = new Vector2(0.4f, 1.2f);
    [SerializeField] Vector2 stayTime = new Vector2(0.8f, 1.5f);
    [SerializeField, Range(0.2f, 1f)] float hardestScale = 0.4f; // speed multiplier at max difficulty

    readonly List<Mole> free = new List<Mole>();
    Coroutine loop;

    public void Begin()
    {
        Stop();
        loop = StartCoroutine(SpawnLoop());
    }

    public void Stop()
    {
        if (loop != null) StopCoroutine(loop);
        loop = null;
        foreach (var m in moles) m.HideInstant();
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            float d = GameManager.Instance.Difficulty01;
            float scale = Mathf.Lerp(1f, hardestScale, d);

            yield return new WaitForSeconds(Random.Range(spawnDelay.x, spawnDelay.y) * scale);

            int count = d > 0.6f ? 2 : 1; // two at once late in the round
            for (int i = 0; i < count; i++)
            {
                Mole m = PickFree();
                if (m) m.Pop(Random.Range(stayTime.x, stayTime.y) * scale);
            }
        }
    }

    Mole PickFree()
    {
        free.Clear();
        foreach (var m in moles) if (!m.IsBusy) free.Add(m);
        return free.Count == 0 ? null : free[Random.Range(0, free.Count)];
    }
}