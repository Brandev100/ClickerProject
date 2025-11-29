using TMPro;
using UnityEngine;

public class GameplayStats : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float baseIncome = 0.1f;
    public float baseDepression = 0.5f;

    public float currentIncome;

    public float currentDepression;

    public float money = 0;

    public TextMeshProUGUI moneyText;

    void Awake()
    {
        currentIncome = baseIncome;
        currentDepression = baseDepression;
    }
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        //Fixing something
        if (moneyText != null)
            moneyText.text = "$" + money.ToString();
    }

    public void AddMoney(float moneyAmount)
    {
        money += moneyAmount;
    }
}
