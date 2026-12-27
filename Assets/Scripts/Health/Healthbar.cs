using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
    public Slider healthSLider;
    public void SetSlider(float amount)
    {
        healthSLider.value = amount;
    }
    public void SetSliderMax(float amount)
    {
        healthSLider.maxValue = amount;
        SetSlider(amount);
    }
}