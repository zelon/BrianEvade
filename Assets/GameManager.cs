using UnityEngine;

using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject icicle;
    public bool isGameOver = false;
    public Text TimeText;
    public Text GameOvertext;
    public Text RestartText;

    private float startTime;
    private float lastIcicleCreationTime;
    private float lastdifficultychangedtime;
    private float creationInterval = 0.7f;
    private float height = 6f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isGameOver = false;
        startTime = Time.time;
        GameOvertext.enabled = false;
        RestartText.enabled = false;

        lastIcicleCreationTime = Time.time;
        lastdifficultychangedtime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver == false)
        {
            TimeText.text = "Time: " + (Time.time - startTime).ToString("F2") + "s";
        }

        // 마지막 생성한 시간이 1초가 지났으면 새로운 고드름 생성
        if (isGameOver == false)
        {
            if (Time.time - lastIcicleCreationTime > creationInterval)
            {
                var newIcicle = Instantiate(icicle);
                newIcicle.transform.position = new Vector3(Random.Range(-8f, 8f), height, 0);
                lastIcicleCreationTime = Time.time;
            }
        }

        if (Time.time - lastdifficultychangedtime > 1f)
        {
            creationInterval = creationInterval - 0.01f;
            height = height + 0.35f;
            lastdifficultychangedtime = Time.time;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        GameOvertext.enabled = true;
        RestartText.enabled = true;
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}
