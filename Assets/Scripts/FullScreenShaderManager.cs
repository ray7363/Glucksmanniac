using System.Collections;
using UnityEngine;

public class FullScreenShaderManager : MonoBehaviour
{
    public static FullScreenShaderManager instance;

    public static bool AreImpactFramesEnabled;
    
    [SerializeField] private Material pixelShader;
    [SerializeField] private Material impactShader;
    [SerializeField] private GameObject impactParticlesPrefab;
    [SerializeField] private float impactDuration = 0.08f;

    private Coroutine impactCoroutine;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        pixelShader.SetFloat("_PixelDensity", 0.1f);
        impactShader.SetFloat("_Active", 0);
        AreImpactFramesEnabled = false;
    }

    private void OnEnable()
    {
        EnemyHP.OnAnyEnemyDamaged += TriggerImpactFrame;
    }

    private void OnDisable()
    {
        EnemyHP.OnAnyEnemyDamaged -= TriggerImpactFrame;
        impactShader.SetFloat("_Active", 0);
    }

    public void TurnOnPixelatedShader() => pixelShader.SetFloat("_PixelDensity", 15);

    public void TurnOffPixelatedShader() => pixelShader.SetFloat("_PixelDensity", 1);

    private void TriggerImpactFrame(Transform enemyTransform)
    {
        if (!AreImpactFramesEnabled) return;

        if (impactParticlesPrefab != null)
        {
            Instantiate(impactParticlesPrefab, enemyTransform.position, Quaternion.identity);
        }

        if (impactCoroutine != null)
        {
            StopCoroutine(impactCoroutine);
        }

        impactCoroutine = StartCoroutine(ImpactRoutine());
    }

    private IEnumerator ImpactRoutine()
    {
        Time.timeScale = 0;
        impactShader.SetFloat("_Active", 1);
        yield return new WaitForSecondsRealtime(impactDuration);
        Time.timeScale = 1;
        impactShader.SetFloat("_Active", 0);
        impactCoroutine = null;
    }

    public void ResetEffects()
    {
        if (impactCoroutine != null) StopCoroutine(impactCoroutine);
        impactCoroutine = null;
        Time.timeScale = 1;
        AreImpactFramesEnabled = false;
        TurnOffPixelatedShader();
        impactShader.SetFloat("_Active", 0);
    }
}