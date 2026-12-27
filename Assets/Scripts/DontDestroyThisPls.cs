using UnityEngine;

public class DontDestroyThisPls : MonoBehaviour
{
    public static DontDestroyThisPls instance;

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
}
