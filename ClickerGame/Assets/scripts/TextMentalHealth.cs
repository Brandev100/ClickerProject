using TMPro;
using UnityEngine;

public class TextMentalHealth : MonoBehaviour
{
    public int index = 0;
    public TextMeshProUGUI mentalText;
    private EmployeeManager employeeManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        employeeManager = FindAnyObjectByType<EmployeeManager>();
    }

    // Update is called once per frame
    void Update()
    {
        mentalText.text = employeeManager.employeeMentalStages[index].ToString();
    }
}
