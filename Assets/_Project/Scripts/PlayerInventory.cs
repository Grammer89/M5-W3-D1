using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] List<ItemSO> _listItemPlayer;
    [SerializeField] LifeController _lifeController;

    private void Awake()
    {
        _lifeController = GetComponent<LifeController>();
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Alpha1))
        {
            UseInventory(1);
        }
        if (Input.GetKey(KeyCode.Alpha2))
        {
            UseInventory(2);
        }
        if (Input.GetKey(KeyCode.Alpha3))
        {
            UseInventory(3);
        }
        if (Input.GetKey(KeyCode.Alpha4))
        {
            UseInventory(4);
        }
    }

    public void UseInventory(int numberItemList)
    {


        foreach (ItemSO item in _listItemPlayer)
        {
            if (item.Id == numberItemList)
            {
                item.Use(gameObject);
                Debug.Log(gameObject.name + " ha usato " + item.Name);

                _listItemPlayer.Remove(item);
                break;

            }

        }



    }

    public void AddItem(ItemSO item)
    {
        _listItemPlayer.Add(item);
    }
}
