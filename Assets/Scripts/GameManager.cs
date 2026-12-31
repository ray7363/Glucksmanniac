using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] private GlucksmannController glucksmann;
    [SerializeField] private GameObject enemyPrefab;
    private List<Transform> enemySpawnPoints = new List<Transform>();
    private List<Transform> enemySpawnPointsInRange = new List<Transform>();
    [SerializeField] private float enemySpawnRange = 20f;
    [SerializeField] private float enemySpawnRate = 2f;
    [SerializeField] private ModifierManager modManager;
    [SerializeField] private ModifierSelectionUI modifierSelectionUI;
    private GlucksmannHP playerHP;
    private float checkTimer; // for optimization, searching every frame isn't optimal
    private float enemySpawnTimer;

    public float EnemySpawnRate => SceneManager.GetActiveScene().buildIndex == 0 ? Mathf.Infinity : SceneManager.GetActiveScene().buildIndex == 2 ? enemySpawnRate -1.5f : SceneManager.GetActiveScene().buildIndex == 3 ? enemySpawnRate - 3.7f : enemySpawnRate;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        enemySpawnTimer = EnemySpawnRate;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        ModifierSelectionUI.onChoiceSelected += NextLevel;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        ModifierSelectionUI.onChoiceSelected -= NextLevel;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (playerHP != null) playerHP.OnDeath -= EndRun;

        glucksmann = FindAnyObjectByType<GlucksmannController>();
        if (modifierSelectionUI == null) modifierSelectionUI = FindAnyObjectByType<ModifierSelectionUI>();

        playerHP = glucksmann != null ? glucksmann.GetComponent<GlucksmannHP>() : null;
        if (playerHP != null) playerHP.OnDeath += EndRun;

        enemySpawnTimer = EnemySpawnRate;
    }

    private void Update()
    {
        checkTimer += Time.deltaTime;
        enemySpawnTimer -= Time.deltaTime;

        if (checkTimer > 0.25)
        {
            if (enemySpawnPoints.Count == 0) return;
            CheckEnemyDistance();
            checkTimer = 0f;
        }

        if (enemySpawnTimer <= 0f)
        {
            SpawnEnemyInRange();
            enemySpawnTimer = EnemySpawnRate;
        }
    }

    public void RegisterSpawnPoints(Transform parentContainer)
    {
        enemySpawnPoints.Clear();
        enemySpawnPointsInRange.Clear();

        foreach (Transform child in parentContainer)
        {
            enemySpawnPoints.Add(child);
        }
        Debug.Log($"Registered {enemySpawnPoints.Count} spawn points");

    }

    private void CheckEnemyDistance()
    {
        foreach (Transform enemy in enemySpawnPoints)
        {
            float distance = Vector3.Distance(enemy.position, glucksmann.transform.position);
            if (distance <= enemySpawnRange && !enemySpawnPointsInRange.Contains(enemy))
                enemySpawnPointsInRange.Add(enemy);
            else
                enemySpawnPointsInRange.Remove(enemy);
        }
    }

    private void SpawnEnemyInRange()
    {
        if (enemyPrefab == null || enemySpawnPointsInRange.Count == 0) return;
        int index = Random.Range(0, enemySpawnPointsInRange.Count);
        Instantiate(enemyPrefab, enemySpawnPointsInRange[index].position, Quaternion.identity);
    }

    public void OnLevelCompleted()
    {
        modManager.AdvanceModifiers();
        modManager.GenerateChoices();
        modifierSelectionUI.ShowChoices(modManager.CurrentChoices);
    }

    private void NextLevel() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

    public void SelectModifier(int index)
    {
        modManager.ApplyChoice(index);

        // StartNextLevel();
    }

    public void EndRun()
    {
        modManager.ResetRun();
        FullScreenShaderManager.instance.ResetEffects();
        SilenceBrokenManager.instance.ClearBrokenSounds();
        modifierSelectionUI.HideChoices();
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
