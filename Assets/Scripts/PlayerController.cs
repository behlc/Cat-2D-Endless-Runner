using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb2d;
    [SerializeField] private float runSpeed;
    [SerializeField] private float maxRunSpeed;
    [SerializeField] private float increaseSpeed;
    [SerializeField] private float increaseInterval;

    [SerializeField] private float decreaseSpawn;
    [SerializeField] private float minDecreaseSpawn;

    private int jumpCount = 0;
    private bool canJump = true;
    [SerializeField] private float moveupSpeed;
    private Animator anim;

    public bool isGameOver = false;

    private ObstacleSpawner GSScript;
    private ScoreSystem SSScript;
    [SerializeField] GameObject gameOverPanel;

    [SerializeField] TMP_Text finalScoreText, finalHighScoreText, msgText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        StartCoroutine("IncreaseGameSpeed");
    }

    // Update is called once per frame
    void Update()
    {
        if (!isGameOver)
        {
            transform.position = Vector3.right * runSpeed * Time.deltaTime + transform.position;
        }

        if (jumpCount == 2)
        {
            canJump = false;
        }

        if (Input.GetKeyDown("space") && canJump && !isGameOver)
        {
            rb2d.linearVelocity = Vector3.up * moveupSpeed;
            anim.SetTrigger("jump");
            jumpCount += 1;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = 0;
            canJump = true;
        }

        if(collision.gameObject.CompareTag("Obstacles") || collision.gameObject.CompareTag("BottomDetector"))
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        anim.SetTrigger("death");
        StopCoroutine("IncreaseGameSpeed");

        StartCoroutine("ShowGameOverPanel");
    }

    IEnumerator IncreaseGameSpeed()
    {
        while(true)
        {
            yield return new WaitForSeconds(increaseInterval);
            if (runSpeed < maxRunSpeed)
            {
                runSpeed += increaseSpeed;
            }

            GSScript = GameObject.Find("GroundSpawner").GetComponent<ObstacleSpawner>();

            if (GSScript.obstacleSpawnInterval > minDecreaseSpawn)
            //if (GameObject.Find("GroundSpawner").GetComponent<ObstacleSpawner>().obstacleSpawnInterval > minDecreaseSpawn)
            {
               //GameObject.Find("GroundSpawner").GetComponent<ObstacleSpawner>().obstacleSpawnInterval -= decreaseSpawn;
                GSScript.obstacleSpawnInterval -= decreaseSpawn;
            }
        
        }

    }

    IEnumerator ShowGameOverPanel()
    {
        yield return new WaitForSeconds(2);
        gameOverPanel.SetActive(true);

        SSScript = GameObject.Find("ScoreDetector").GetComponent<ScoreSystem>();

        //finalScoreText.text = "Score : " + GameObject.Find("ScoreDetector").GetComponent<ScoreSystem>().score;

        //finalScoreText.text = "Score : " + SSScript.score;

        finalHighScoreText.text = "High Score : " + PlayerPrefs.GetInt("HighScore");
        finalScoreText.text = " ";
        msgText.text = " ";

        if(SSScript.isAchieve)
        {
            msgText.text = "**New High Score Achieved**";
        } else
        {
            finalScoreText.text = "Score : " + SSScript.score;
        }


    }

    public void JumpButton()
    {
        if (canJump && !isGameOver)
        {
            rb2d.linearVelocity = Vector3.up * moveupSpeed;
            anim.SetTrigger("jump");
            jumpCount += 1;
        }
    }

}



