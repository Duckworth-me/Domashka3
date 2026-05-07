using UnityEngine;
using TMPro;

public class BoosterUI : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public GameObject timerPanel;

    private float timeLeft;
    private bool isActive = false;

    void Start()
    {
        if (timerPanel != null) timerPanel.SetActive(false);
    }

    // Цей метод МАЄ називатися ShowTimer
    public void ShowTimer(float duration)
    {
        timeLeft = duration;
        isActive = true;
        if (timerPanel != null) timerPanel.SetActive(true);
    }

    void Update()
    {
        if (isActive)
        {
            timeLeft -= Time.deltaTime;
            if (timerText != null)
            {
                timerText.text = "BOOST: " + Mathf.Ceil(timeLeft).ToString() + "s";
            }

            if (timeLeft <= 0)
            {
                isActive = false;
                if (timerPanel != null) timerPanel.SetActive(false);
            }
        }
    }
}