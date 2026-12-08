using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private InventoryConfig itemConfig;
    [SerializeField] private int findFood;
    [SerializeField] private int findWater;
    public void AddItem(ItemTypes.items item)
    {
        if (item == ItemTypes.items.water)
        {
            itemConfig.water++;
        }
        else if (item == ItemTypes.items.food)
        {
            itemConfig.food++;
        }
        else if (item == ItemTypes.items.ammo)
        {
            itemConfig.ammo += 3;
        }

        if(itemConfig.water == findWater && itemConfig.food == findFood)
        {
            //game end
        }
    }
}
