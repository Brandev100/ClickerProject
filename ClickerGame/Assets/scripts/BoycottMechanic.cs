using UnityEngine;
using UnityEngine.UI;

public class BoycottMechanic : MonoBehaviour
{
    public float maxBoycottAmount = 10000;
    public float currentBoycottAmount = 0;

    private LoseGame loseCondition;

    public Slider boycottMeter;
    //if currentBoycottAmount is equal to the max amount, you lose.
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        loseCondition = FindAnyObjectByType<LoseGame>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddBoycott(float amount)
    {
        currentBoycottAmount += amount;
        boycottMeter.value = currentBoycottAmount/maxBoycottAmount;
        if (currentBoycottAmount >= maxBoycottAmount)
            loseCondition.GameOver("You got unfairly boycotted!");
    }

}
