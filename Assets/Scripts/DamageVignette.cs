using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DamageVignette : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float maxOpacity = 0.45f;
    [SerializeField] private float fadeOutDuration = 0.5f;
    [SerializeField] private AudioClip[] hurtSounds;

    private int hurtSoundIndex = 0;
    private Image vignetteImage;
    private GlucksmannHP playerHP;
    private Tween fadeTween;

    private void Awake()
    {
        vignetteImage = GetComponent<Image>();
    }

    private void Start()
    {
        playerHP = FindAnyObjectByType<GlucksmannHP>();
        if (playerHP != null) playerHP.OnDamaged += Flash;
    }

    private void OnDestroy()
    {
        if (playerHP != null) playerHP.OnDamaged -= Flash;
        fadeTween?.Kill();
    }

    private void Flash(float damage, IDamager damager)
    {
        fadeTween?.Kill();

        SoundFXManager.instance.PlaySound(hurtSounds[hurtSoundIndex], transform, 1f);
        if (hurtSoundIndex == hurtSounds.Length - 1) hurtSoundIndex = 0;
            else hurtSoundIndex++;
        Color c = vignetteImage.color;
        c.a = maxOpacity;
        vignetteImage.color = c;

        fadeTween = vignetteImage.DOFade(0f, fadeOutDuration).SetEase(Ease.OutQuad);
    }
}
