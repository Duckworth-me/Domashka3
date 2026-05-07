using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private Slider HP_slider;
    [SerializeField] private PlayerHP playerHP;

    void Start()
    {
        HP_slider.value = playerHP.hp / (float)playerHP.maxHp;
    }

    void Update()
    {
       
        HP_slider.value = playerHP.hp / (float)playerHP.maxHp;
    }
}