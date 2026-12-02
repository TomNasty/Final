using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthSlide : MonoBehaviour
{
    public Slider slider;
    public void SetHealth(int health)
    {
        slider.value = health;
    }
}
