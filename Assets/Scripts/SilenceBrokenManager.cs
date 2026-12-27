using System.Collections.Generic;
using UnityEngine;

public class SilenceBrokenManager : MonoBehaviour
{
    public static SilenceBrokenManager instance;
    
    private List<AudioClip> brokenSounds = new List<AudioClip>();
    private float randomTimer;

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
    
    private void Update()
    {
        if (brokenSounds != null && brokenSounds.Count > 0)
        {
            foreach (AudioClip brokenSound in brokenSounds)
            {
                if (randomTimer <= 0f)
                {
                    SoundFXManager.instance.PlaySound(brokenSound, transform);
                    float randomInterval = Random.Range(1f, 10f);
                    randomTimer = randomInterval;
                }
                else if (randomTimer > 0f)
                {
                    randomTimer -= Time.deltaTime;
                }
            }
        }
    }

    public void AddBrokenSound(AudioClip brokenSound)
    {
        brokenSounds.Add(brokenSound);
    }

    public void ClearBrokenSounds()
    {
        brokenSounds.Clear();
    }
}