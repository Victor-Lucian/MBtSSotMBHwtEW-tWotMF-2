using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RageBar : MonoBehaviour
{
    public Slider slider; 

    public void MaxRage(int health)
    {
        slider.maxValue = health;
        slider.value = health;
    }

    public void SetRage(int health)
    {
        slider.value = health;
    }
}
