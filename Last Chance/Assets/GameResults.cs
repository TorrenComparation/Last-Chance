using TMPro;
using UnityEngine;

public class GameResults : MonoBehaviour
{
    [SerializeField]private InventoryConfig inventoryConfig;
    [SerializeField] private Animator panelAnimator;
    [SerializeField] private TextMeshProUGUI foodText;
    [SerializeField] private TextMeshProUGUI waterText;
    [SerializeField] private TextMeshProUGUI resultText;

    public void Survived()
    {
        panelAnimator.CrossFade("PopUp", 0f, 0);
        foodText.text = inventoryConfig.food.ToString();
        waterText.text = inventoryConfig.water.ToString();
        resultText.text = "Survived";
        resultText.color = Color.green;
    }
    public void Dead()
    {
        panelAnimator.CrossFade("PopUp", 0f, 0);
        foodText.text = inventoryConfig.food.ToString();
        waterText.text = inventoryConfig.water.ToString();
        resultText.text = "Dead";
        resultText.color = Color.red;
    }
}
