using UnityEngine;

public class Pickup : MonoBehaviour
{
    [SerializeField] ItemSO _item;
    private const string _tagPlayer = "Player";
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(_tagPlayer)) return;

        PlayerInventory playerInventory = other.gameObject.GetComponent<PlayerInventory>();
        if (playerInventory != null)
        {
            playerInventory.AddItem(_item);
            Debug.Log(other.gameObject.name + " ha recuperato:" + _item.Name);
        }
        Destroy(gameObject);
    }

}
