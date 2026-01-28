using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 
using System.Collections.Generic; 

public class BallController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject gameOverPanel;
    public GameObject winPanel;

    [Header("UI Text")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    private int score = 0;
    private int lives = 3;
    private Vector3 startPosition;
    private Rigidbody rb;

    private HashSet<GameObject> hitTargets = new HashSet<GameObject>();

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;

        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
        UpdateUI();
    }

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Target"))
        {
            MeshRenderer targetRenderer = collision.gameObject.GetComponent<MeshRenderer>();
            if (targetRenderer != null)
            {
                targetRenderer.material.color = Color.yellow;
            }

            if (!hitTargets.Contains(collision.gameObject))
            {
                hitTargets.Add(collision.gameObject);
                score += 10;
                UpdateUI();

                if (hitTargets.Count >= 4)
                {
                    WinGame();
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hazard"))
        {
            LoseLife();
        }
    }

    void LoseLife()
    {
        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            transform.position = startPosition;
            
            rb.linearVelocity = Vector3.zero; 
            rb.angularVelocity = Vector3.zero;
        }
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
    }

    void WinGame()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0;
    }

    void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void RestartGame()
    {
        Time.timeScale = 1; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}