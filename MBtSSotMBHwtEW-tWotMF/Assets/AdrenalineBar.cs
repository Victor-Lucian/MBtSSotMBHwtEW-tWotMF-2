using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdrenalineBar : MonoBehaviour
{
    public Slider slider;

    public void MaxAdrenaline(int health)
    {
        slider.maxValue = health;
        slider.value = health;
    }

    public void SetAdrenaline(int health)
    {
        slider.value = health;
    }
}
