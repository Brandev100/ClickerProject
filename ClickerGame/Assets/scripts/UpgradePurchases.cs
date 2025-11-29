using UnityEngine;

public class UpgradePurchases : MonoBehaviour
{
    private GameplayStats playerMoney;
    private Prices upgradePrices;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMoney = FindAnyObjectByType<GameplayStats>();
        upgradePrices = FindAnyObjectByType<Prices>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PurchaseEmployees(int amount)
    {
        if (playerMoney.money >= upgradePrices.stanleyCost * amount)
        {
            FindAnyObjectByType<EmployeeManager>().AddHumanEmployees(amount);
            playerMoney.money -= amount * upgradePrices.stanleyCost;
        }
    }
}
