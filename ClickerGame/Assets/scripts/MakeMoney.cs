using System.Linq;
using TMPro;
using UnityEngine;

public class MakeMoney : MonoBehaviour
{
    private GameplayStats stats;

    public TextMeshProUGUI currentProfit;

    EmployeeManager employees;
    BoycottMechanic boycottMeasure;
    //Make a stats script
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stats = FindAnyObjectByType<GameplayStats>();
        employees = FindAnyObjectByType<EmployeeManager>();
        boycottMeasure = FindAnyObjectByType<BoycottMechanic>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GenerateIncome()
    {
        if (employees != null && boycottMeasure != null && stats != null)
        {
            float income = stats.currentIncome;
            float depression = stats.currentDepression;
            float profit = Mathf.RoundToInt(income * (employees.GetAIEmployees() + employees.GetHumanEmployees()));
            stats.AddMoney(profit);
            float totalBoycottGain = 0;
            for (int i = 0; i < employees.employeeMentalStages.Count(); i++)
            {
                totalBoycottGain += employees.employeeMentalStages[i] * (i+1) *depression;
                //Gets the number of employees in each mental stage and adds boycott based on what stage they are.
            }
            boycottMeasure.AddBoycott(totalBoycottGain);
        }
    }
    
}
