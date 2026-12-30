using UnityEngine;

public class EnemySpawnPointGroup : MonoBehaviour
{
    private void Start()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.RegisterSpawnPoints(transform);
        }
    }
}