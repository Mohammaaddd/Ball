using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int score = 0;
    PlayerHealth health;

    [SerializeField] GameObject healthCanvas;
    [SerializeField] GameObject PauseMenuCanvas;
    [SerializeField] GameObject deathMenuCanvas;
    [SerializeField] GameObject player;
    [SerializeField] TextMeshProUGUI scoreText;

    PlayerMovement playerMovement;

    private void Awake()
    {
        health = FindAnyObjectByType<PlayerHealth>();
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        
        if (instance == null)
        {
            instance = this;
        }
    }
    private void Start()
    {
        score = 0;
    }

    private void Update()
    {
        scoreText.text = score.ToString();
        if(PauseMenuCanvas.activeSelf && (Input.GetMouseButtonDown(0) || Input.touchCount > 0 || Input.anyKeyDown))
        {
            healthCanvas.SetActive(true);
            float timer = 0f;
            float maxTimer = 0.3f;
            Time.timeScale = 1;
            PauseMenuCanvas.SetActive(false);
            //while (true)
            //{
            //    if (timer < maxTimer)
            //    {
            //        timer += Time.deltaTime;
            //    }
            //    else
            //    {
            //        player.GetComponent<PlayerMovement>().enabled = true;
            //    }

            //}
            StartCoroutine(PlayerActive());
        }

        if(health.health <= 0)
        {
            Time.timeScale = 0;
            player.GetComponent<PlayerMovement>().enabled = false;
            healthCanvas.SetActive(false);
            deathMenuCanvas.SetActive(true);
        }
    }

    public void Pause()
    {
        healthCanvas.SetActive(false);
        player.GetComponent<PlayerMovement>().enabled = false;
        Time.timeScale = 0;
        PauseMenuCanvas.SetActive(true);
    }

    public void TryAgain()
    {

        deathMenuCanvas.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public void PlayerRespawn()
    {
        //player.GetComponent<PlayerMovement>().enabled = false;
        Time.timeScale = 1f;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
        player.transform.position = new Vector3(0, 6, 5);
        playerMovement.hasMoved = false;
        playerMovement.canJump = true;
        playerMovement.isAimimg = false;
        health.health = 100;
        deathMenuCanvas.SetActive(false);
        StartCoroutine(PlayerActive());
    }

    IEnumerator PlayerActive()
    {
        yield return new WaitForSeconds(0.1f);
        player.GetComponent<PlayerMovement>().enabled = true;
    }
}
