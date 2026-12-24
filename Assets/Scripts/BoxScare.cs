using UnityEngine;

public class BoxScare : MonoBehaviour
{
    public GameObject boxHolder;
    [SerializeField] Rigidbody lamp;
    [SerializeField] AudioSource crashSound;

    bool triggered;

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        triggered = true;

        if (boxHolder != null) boxHolder.SetActive(false);
        if (lamp != null) lamp.isKinematic = false;
        if (crashSound != null) crashSound.Play();
    }
}