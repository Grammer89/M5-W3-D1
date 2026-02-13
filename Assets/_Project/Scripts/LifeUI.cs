using TMPro;
using UnityEngine;

public class LifeUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _text;

    public void ChangeHPUI(int hp)
    {
        _text.text = hp.ToString();
    }
}
