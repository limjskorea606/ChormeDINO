using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance {  get; private set; }

    public float initialGameSpeed = 5f;
    public float gameSpeedIncrease = 0.1f;
    public float gameSpeed {  get; private set; }

    public Player player;
    public Spawner spawner;

    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public Button retryButton;

    private float score;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        NewGame();
    }

    public void NewGame() //새로운 게임 시작 시 전부 초기화.
    {
        //화면에 소환된 장애물 오브젝트 전부를 foreach로 찾아 Destroy.
        Obstacle[] obstacles = FindObjectsByType<Obstacle>(FindObjectsSortMode.None);

        foreach (var obstacle in obstacles)
        {
            Destroy(obstacle.gameObject);
        }
        //아래는 기본적인 게임 값들 초기화
        gameSpeed = initialGameSpeed;
        score = 0f;
        enabled = true;

        player.gameObject.SetActive(true);
        spawner.gameObject.SetActive(true);

        gameOverText.gameObject.SetActive(false);
        retryButton.gameObject.SetActive(false);
    }

    public void GameOver() // 게임 오버 시에 정지 및 게임 오버 화면 구성
    {
        // 게임 오버 시 정지
        gameSpeed = 0f;
        enabled = false;

        player.gameObject.SetActive(false);
        spawner.gameObject.SetActive(false);
        // 게임 오버 텍스트 & Retry 버튼 활성화
        gameOverText.gameObject.SetActive(true);
        retryButton.gameObject.SetActive(true);
        //스코어 업데이트
        UpdateHighScore();
    }

    private void Update()
    {
        //게임 속도가 시간이 지남에 따라 조금씩 빨라짐
        gameSpeed += gameSpeedIncrease * Time.deltaTime;
        score += gameSpeed * Time.deltaTime;
        scoreText.text = Mathf.FloorToInt(score).ToString("D5");
    }

    private void UpdateHighScore() // 최고 점수 갱신 함수
    {
        float highScore = PlayerPrefs.GetFloat("highScore", 0);

        // 직전 점수가 최고점보다 높을 때 갱신
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.GetFloat("highScore", highScore);
        }

        highScoreText.text = Mathf.FloorToInt(highScore).ToString("D5");
    }
}