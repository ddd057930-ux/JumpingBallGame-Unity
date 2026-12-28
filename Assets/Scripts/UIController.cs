using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Text statusText;
    public Slider healthSlider;
    public Slider speedSlider;
    public Toggle invincibleToggle;
    public GameObject player;

    private int clickCount = 0;

    public void OnButtonClick()
    {
        clickCount++;
        if (statusText != null)
            statusText.text = "Кнопка нажата " + clickCount + " раз";

        // Меняем цвет объекта при каждом третьем нажатии
        if (clickCount % 3 == 0 && player != null)
        {
            Renderer rend = player.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = Color.yellow;
            }
        }
    }

    public void OnSliderChanged(float value)
    {
        if (statusText != null)
            statusText.text = $"Здоровье: {value:F0}";
    }

    public void OnSpeedSliderChanged(float value)
    {
        if (player != null)
        {
            SimpleMovement sm = player.GetComponent<SimpleMovement>();
            if (sm != null) sm.speed = value;
        }
        if (statusText != null)
            statusText.text = $"Скорость: {value:F1}";
    }

    public void OnToggleChanged(bool isOn)
    {
        if (statusText != null)
        {
            statusText.text = isOn
                ? "Режим неуязвимости ВКЛЮЧЁН"
                : "Режим неуязвимости ВЫКЛЮЧЕН";
        }
    }
}
