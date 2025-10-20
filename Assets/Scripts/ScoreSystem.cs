using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreSystem : MonoBehaviour
{
    public int score = 0;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text highScoreText;
    private int currentHighScore;
    public bool isAchieve = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHighScore = PlayerPrefs.GetInt("HighScore");
        //highScoreText.text = "High Score : " + PlayerPrefs.GetInt("HighScore");
        highScoreText.text = "High Score : " + currentHighScore;
    }

    // Update is called once per frame
    void Update()
    {
        if(GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().isGameOver)
        {
            //if (PlayerPrefs.GetInt("HighScore") < score)
            if ((currentHighScore) < score)
            {
                PlayerPrefs.SetInt("HighScore", score);
                isAchieve = true;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Obstacles"))
        {
            score += 1;
            scoreText.text = "Score : " + score;
        }
    }
}