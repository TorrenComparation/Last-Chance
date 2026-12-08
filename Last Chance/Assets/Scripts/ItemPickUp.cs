using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [Header("Item settings")]
    [SerializeField] private ItemTypes.items item;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Inventory inventory = other.GetComponent<Inventory>();

            if (inventory != null)
            {
                inventory.AddItem(item);
                Destroy(gameObject);
            }
        }
    }
}
