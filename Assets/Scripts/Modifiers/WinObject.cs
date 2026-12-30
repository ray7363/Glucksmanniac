using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class WinObject : MonoBehaviour
{
    [SerializeField] private AudioClip winSound;
    [SerializeField] private ParticleSystem winParticles;
    private bool hasBeenActivated;
    
    private void OnTriggerEnter(Collider other)
    {
        if (hasBeenActivated) return;
        if (!other.TryGetComponent(out GlucksmannController glucksmann)) return;
        StartCoroutine(winCoroutine());
    }

    private IEnumerator winCoroutine()
    {
        hasBeenActivated = true;
        winParticles.Play();
        SoundFXManager.instance.PlaySound(winSound, transform);
        yield return new WaitForSeconds(3f);
        GameManager.instance.OnLevelCompleted();
    }
}