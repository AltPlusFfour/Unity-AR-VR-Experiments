using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

public class WaccaGame : MonoBehaviour
{
    public Transform[] tips;
    public TextMeshPro scoreText;
    public float innerRadius = 0.08f;
    public float outerRadius = 0.4f;
    public float bpm = 90f;
    public float approach = 1.6f;
    public int totalNotes = 40;

    const int Lanes = 8;
    const float Step = 360f / Lanes;

    class Note { public int lane; public double time; public Transform t; public bool done; }

    readonly List<Note> notes = new List<Note>();
    Material[] laneMats = new Material[Lanes];
    Color[] laneBase = new Color[Lanes];
    float[] flash = new float[Lanes];
    bool[] wasDown;
    double startTime;
    int score, combo, maxCombo;
    string lastJudge = "";

    void Start()
    {
        wasDown = new bool[tips.Length];
        Shader sh = Shader.Find("Universal Render Pipeline/Unlit");
        if (sh == null) sh = Shader.Find("Sprites/Default");
        for (int i = 0; i < Lanes; i++) BuildLane(i, sh);

        int prev = -1;
        for (int i = 0; i < totalNotes; i++)
        {
            int lane = Random.Range(0, Lanes);
            if (lane == prev) lane = (lane + 1) % Lanes;
            prev = lane;
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(c.GetComponent<Collider>());
            c.transform.SetParent(transform, false);
            var m = new Material(sh);
            m.color = Color.white;
            c.GetComponent<Renderer>().sharedMaterial = m;
            c.SetActive(false);
            notes.Add(new Note { lane = lane, time = 3.0 + i * 60.0 / bpm, t = c.transform });
        }
        startTime = Time.timeAsDouble + 2.0;
        UpdateText();
    }

    void BuildLane(int i, Shader sh)
    {
        var go = new GameObject("Lane" + i);
        go.transform.SetParent(transform, false);
        const int seg = 8;
        float a0 = i * Step + 1f;
        float a1 = (i + 1) * Step - 1f;
        var v = new Vector3[(seg + 1) * 2];
        var tri = new int[seg * 6];
        for (int s = 0; s <= seg; s++)
        {
            float a = Mathf.Lerp(a0, a1, (float)s / seg) * Mathf.Deg2Rad;
            var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            v[s * 2] = d * innerRadius;
            v[s * 2 + 1] = d * outerRadius;
        }
        for (int s = 0; s < seg; s++)
        {
            int b = s * 2, t = s * 6;
            tri[t] = b; tri[t + 1] = b + 2; tri[t + 2] = b + 1;
            tri[t + 3] = b + 1; tri[t + 4] = b + 2; tri[t + 5] = b + 3;
        }
        var mesh = new Mesh { vertices = v, triangles = tri };
        mesh.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mat = new Material(sh);
        laneBase[i] = Color.HSVToRGB((float)i / Lanes, 0.5f, 0.35f);
        mat.color = laneBase[i];
        go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        laneMats[i] = mat;
    }

    void Update()
    {
        double now = Time.timeAsDouble - startTime;
        float beat = (float)(now * bpm / 60.0);
        float pulse = now > 0 ? 1f - (beat - Mathf.Floor(beat)) : 0f;
        for (int i = 0; i < Lanes; i++)
        {
            flash[i] = Mathf.Max(0f, flash[i] - Time.deltaTime * 4f);
            laneMats[i].color = Color.Lerp(laneBase[i], Color.white, Mathf.Clamp01(pulse * 0.2f + flash[i]));
        }

        int alive = 0;
        foreach (var n in notes)
        {
            if (n.done) continue;
            alive++;
            double p = (now - (n.time - approach)) / approach;
            if (p < 0) continue;
            if (now - n.time > 0.2) { Register(n, "Miss"); continue; }
            if (!n.t.gameObject.activeSelf) n.t.gameObject.SetActive(true);
            float r = Mathf.Lerp(innerRadius, outerRadius, (float)p);
            float a = (n.lane + 0.5f) * Step;
            float rad = a * Mathf.Deg2Rad;
            n.t.localPosition = new Vector3(Mathf.Cos(rad) * r, 0.005f, Mathf.Sin(rad) * r);
            n.t.localRotation = Quaternion.Euler(0f, -a - 90f, 0f);
            n.t.localScale = new Vector3(Mathf.Max(0.02f, r * Step * Mathf.Deg2Rad * 0.7f), 0.008f, 0.03f);
        }

        for (int k = 0; k < tips.Length; k++)
        {
            Vector3 l = transform.InverseTransformPoint(tips[k].position);
            float r = new Vector2(l.x, l.z).magnitude;
            bool down = l.y < 0.04f && l.y > -0.15f && r > innerRadius && r < outerRadius + 0.06f;
            if (down && !wasDown[k])
            {
                float ang = Mathf.Atan2(l.z, l.x) * Mathf.Rad2Deg;
                if (ang < 0) ang += 360f;
                int lane = Mathf.Min(Lanes - 1, (int)(ang / Step));
                flash[lane] = 0.7f;
                Hit(lane, now, k);
            }
            wasDown[k] = down;
        }

        if (alive == 0 && now > 0) scoreText.text = "Final " + score + "\nMax combo " + maxCombo;
    }

    void Hit(int lane, double now, int hand)
    {
        Note best = null;
        double bd = 0.2;
        foreach (var n in notes)
        {
            if (n.done || n.lane != lane) continue;
            double d = System.Math.Abs(n.time - now);
            if (d < bd) { bd = d; best = n; }
        }
        if (best == null) return;
        Register(best, bd < 0.06 ? "Perfect" : bd < 0.12 ? "Great" : "Good");
        var dev = InputDevices.GetDeviceAtXRNode(hand == 0 ? XRNode.LeftHand : XRNode.RightHand);
        dev.SendHapticImpulse(0, 0.6f, 0.05f);
    }

    void Register(Note n, string j)
    {
        n.done = true;
        n.t.gameObject.SetActive(false);
        lastJudge = j;
        if (j == "Miss") combo = 0;
        else
        {
            combo++;
            maxCombo = Mathf.Max(maxCombo, combo);
            score += j == "Perfect" ? 300 : j == "Great" ? 200 : 100;
        }
        UpdateText();
    }

    void UpdateText()
    {
        scoreText.text = "Score " + score + "\nCombo " + combo + "\n" + lastJudge;
    }
}