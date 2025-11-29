using TMPro;
using UnityEngine;

public class LoseScreenDisplay : MonoBehaviour
{
    public TextMeshProUGUI loseConditionText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI goalNumberText;
    public TextMeshProUGUI firedNumberText;

    void OnEnable()
    {
        PlaythroughStats stats = FindAnyObjectByType<PlaythroughStats>();
        if (stats != null)
        {
            loseConditionText.text = stats.reasonForLosing;
            string minutes = Mathf.FloorToInt(Time.time / 60).ToString();
            string seconds = Mathf.FloorToInt(Time.time % 60).ToString();
            if (Mathf.FloorToInt(Time.time % 60) < 10)
            {
                seconds = "0" + seconds;
                //Adds a 0 character before showing the number of seconds
            }
            timeText.text = minutes + ":" + seconds;
            goalNumberText.text = stats.highestGoalAchieved.ToString();
            firedNumberText.text = stats.workersFired.ToString();
            stats.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
