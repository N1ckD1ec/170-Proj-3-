using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    float timeElapsed = 0f;
    TextMeshProUGUI timerText;

    // Update is called once per frame
    void Start()
    {
        timerText = GetComponent<TextMeshProUGUI>();
    }
    void Update()
    {
        timeElapsed += Time.deltaTime;
        formatToTime(timeElapsed);
    }
    void formatToTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60F);
        int seconds = Mathf.FloorToInt(time - minutes * 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
