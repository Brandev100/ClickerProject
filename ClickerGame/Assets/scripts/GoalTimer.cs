using TMPro;
using UnityEngine;


public class GoalTimer : MonoBehaviour
{
    float timer;

    [SerializeField] float timeLimit = 90;

    int currentQuarter = 1;

    int currentYear = 1;

    [SerializeField] TextMeshProUGUI timerText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        resetTimer();
    }

    void OnEnable()
    {
        resetTimer();
    }

    public void resetTimer()
    {
        timer = Time.time + timeLimit;
        //Even though this is just one line, I need another script to be able to do this.
        //Hence the function.
    }


    // Update is called once per frame
    void Update()
    {
        float timerValue = Mathf.Clamp(Mathf.Ceil(timer - Time.time),0,timeLimit);
        timerText.text = timerValue.ToString();
        if(timerValue <= 0)
            FindAnyObjectByType<LoseGame>().GameOver("You lazily didn't reach the goal!");
    }
}
