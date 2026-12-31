using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinObject : MonoBehaviour, IDamager
{
    [SerializeField] private AudioClip winSound;
    [SerializeField] private ParticleSystem winParticles;
    [SerializeField] private GameObject winGameImage;
    private bool hasBeenActivated;
    private bool isLastScene => SceneManager.GetActiveScene().buildIndex == SceneManager.sceneCountInBuildSettings - 1;
    public float Damage => 10000f;
    public Transform SourceTransform { get; }
    private IDamageable playerhp;

    private void OnTriggerEnter(Collider other)
    {
        if (hasBeenActivated) return;
        if (!other.TryGetComponent(out GlucksmannController glucksmann)) return;
        playerhp = other.gameObject.GetComponent<IDamageable>();
        if (!isLastScene) StartCoroutine(winCoroutine());
        else StartCoroutine(winGameCoroutine());
    }

    private IEnumerator winCoroutine()
    {
        hasBeenActivated = true;
        winParticles.Play();
        SoundFXManager.instance.PlaySound(winSound, transform);
        yield return new WaitForSeconds(3f);
        GameManager.instance.OnLevelCompleted();
    }

    private IEnumerator winGameCoroutine()
    {
        winGameImage.SetActive(true);
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(3f);
        Time.timeScale = 1f;
        playerhp.TakeDamage(Damage, this);
    }
    
}