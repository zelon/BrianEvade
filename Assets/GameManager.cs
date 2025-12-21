using UnityEngine;

using UnityEngine.UI;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Text TimeText;
    public Text GameOvertext;
    public Text RestartText;

    private float startTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startTime = Time.time;
        GameOvertext.enabled = false;
        RestartText.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        TimeText.text = "Time: " + (Time.time - startTime).ToString("F2") + "s";
    }
}
