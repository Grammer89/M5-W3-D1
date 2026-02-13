using UnityEngine;
using UnityEngine.Events;

public class LifeController : MonoBehaviour
{
    [SerializeField] int _hpMax = 100;
    [SerializeField] UnityEvent<int> OnChangeHealth ;
    private int _hp = 1;

    public void HealHP(int hp)
    {
        _hp += hp;
        OnChangeHealth.Invoke(_hp);

    }

}
