using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(AudioSource))]
public class VRFeedback : MonoBehaviour
{
    public AudioClip grabSound;
    public AudioClip collisionSound;

    [Range(0f, 1f)] public float hapticStrength = 0.5f;
    public float hapticDuration = 0.2f;

    private XRGrabInteractable grabInteractable;
    private AudioSource audioSource;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrab);
    }

    void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        // Play grab sound
        if (grabSound != null)
            audioSource.PlayOneShot(grabSound);

        // Vibrate the controller that grabbed the cube
        if (args.interactorObject is XRBaseInputInteractor controllerInteractor)
            controllerInteractor.SendHapticImpulse(hapticStrength, hapticDuration);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Only play if the hit was hard enough
        if (collisionSound != null && collision.relativeVelocity.magnitude > 0.5f)
            audioSource.PlayOneShot(collisionSound);
    }
}