using UnityEngine;

public class PinMovement : MonoBehaviour
{
    public float speed = 10f;
    public AudioClip popSound;
    public float popVolume = 1f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; 
    }

    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);

        if (transform.position.y > Camera.main.orthographicSize + 5)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Balloon"))
{
    if (popSound != null)
        AudioSource.PlayClipAtPoint(popSound, transform.position, popVolume);

    // Calculate score based on balloon size
    float size = collision.transform.localScale.x;   // Assuming uniform scaling
    int points = Mathf.RoundToInt(size * 10f);       // e.g. size 1 = 10 pts, size 2 = 20 pts

    // Add score
    if (ScoreManager.Instance != null)
        ScoreManager.Instance.AddScore(points);

    if (LevelManager.Instance != null)
        LevelManager.Instance.LoadNextLevel();


    Destroy(collision.gameObject);
    Destroy(gameObject);
}
    else if (collision.CompareTag("Bird"))
    {
        // Bird blocks the pin
        Destroy(gameObject);
    }

}
    }

