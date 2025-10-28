using UnityEngine;

public class BalloonGrow : MonoBehaviour
{
    public float growAmount = 0.1f;      // How much the balloon grows each step
    public float growInterval = 1f;      // Time (seconds) between each growth
    public float maxScale = 3f;          // Maximum allowed size before it pops
    public AudioClip popSound;           // Optional: sound when it bursts automatically
    public float popVolume = 1f;

    void Start()
    {
        // Make the balloon grow every few seconds
        InvokeRepeating("Grow", 0f, growInterval);
    }

    void Grow()
    {
        transform.localScale += new Vector3(growAmount, growAmount, 0f);

        if (transform.localScale.x >= maxScale)
        {
            if (popSound != null)
                AudioSource.PlayClipAtPoint(popSound, transform.position, popVolume);

            CancelInvoke("Grow");
            Destroy(gameObject);

            if (LevelManager.Instance != null)
                LevelManager.Instance.RestartLevel();
        }
    }
}