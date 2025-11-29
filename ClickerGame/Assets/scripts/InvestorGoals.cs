using TMPro;
using UnityEngine;

public class InvestorGoals : MonoBehaviour
{
    private int goalsAchieved = 0;
    public int baseInvestorValue = 10;
    private float investorGoal;

    public TextMeshProUGUI goalText;

    //Needs exponential growth
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        investorGoal = CalculateGoal();
        goalText.text = "$" + investorGoal.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (FindAnyObjectByType<GameplayStats>().money >= investorGoal)
        {
            AccomplishGoal();
        }
        
    }

    public void AccomplishGoal()
    {
        FindAnyObjectByType<PlaythroughStats>().highestGoalAchieved = investorGoal;
        goalsAchieved += 1;
        investorGoal = CalculateGoal();
        goalText.text = "$" + investorGoal.ToString();
        FindAnyObjectByType<GoalTimer>().resetTimer();
    }

    public int CalculateGoal()
    {
        int goal = Mathf.RoundToInt(Mathf.Pow(baseInvestorValue * (goalsAchieved + 1),2));
        return goal;
    }
    
}
