using TMPro;
using UnityEngine;

public class PriceUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] int amount;
    private float cost; 

    private Prices pricesRef;
    void Start()
    {
        pricesRef = FindAnyObjectByType<Prices>();
        cost = amount * pricesRef.stanleyCost;
        text.text = "$" + cost.ToString();
    }

}
